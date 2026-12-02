using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Sqlite;
using DistopiaUtopica.Repositories;
using system_books.Models;

namespace DistopiaUtopica.Services
{
    public class PrestamoService
    {
        private readonly IPrestamoRepository _repositorio;
        private readonly ILibroRepository? _libroRepositorio;
        private readonly IUsuarioRepository? _usuarioRepositorio;

        public PrestamoService(
            IPrestamoRepository repositorio,
            ILibroRepository? libroRepositorio = null,
            IUsuarioRepository? usuarioRepositorio = null)
        {
            _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
            _libroRepositorio = libroRepositorio;
            _usuarioRepositorio = usuarioRepositorio;
        }

        private static bool EsPrestamoVencido(Prestamo p)
        {
            if (p.Estado == EstadoPrestamo.Devuelto)
                return false;

            if (p.Estado == EstadoPrestamo.Vencido)
                return true;

            DateTime fechaLimiteEfectiva = p.FechaLimite != default
                ? p.FechaLimite
                : p.FechaPrestamo.AddDays(7);

            return DateTime.Now > fechaLimiteEfectiva || (DateTime.Now - p.FechaPrestamo).TotalDays > 7;
        }

        private static bool EsPrestamoActivoVigente(Prestamo p)
        {
            return p.Estado != EstadoPrestamo.Devuelto && !EsPrestamoVencido(p);
        }

        // KPIs (total y activos resueltos con ExecuteScalar en el repositorio)
        public int ObtenerTotalPrestamos() => _repositorio.ContarTotal();

        public int ObtenerPrestamosActivos() => _repositorio.ContarActivos();

        public int ObtenerPrestamosVencidos() => _repositorio.ObtenerTodos().Count(EsPrestamoVencido);

        public int ObtenerPrestamosDevueltos() => _repositorio.ObtenerTodos().Count(p => p.Estado == EstadoPrestamo.Devuelto);

        public double ObtenerPromedioDiasPrestamo()
        {
            var devueltos = _repositorio.ObtenerTodos().Where(p => p.FechaDevolucion.HasValue).ToList();
            if (!devueltos.Any()) return 0;

            return devueltos.Average(p => (p.FechaDevolucion!.Value - p.FechaPrestamo).TotalDays);
        }

        // Registrar préstamo validando reglas de negocio y usando transacción
        public void AgregarPrestamo(Prestamo prestamo)
        {
            if (prestamo == null)
                throw new DatosInvalidosException("El préstamo no puede ser nulo.");
            if (prestamo.LibroPrestado == null)
                throw new DatosInvalidosException("Debe asociar un libro al préstamo.");
            if (prestamo.UsuarioPrestatario == null)
                throw new DatosInvalidosException("Debe asociar un usuario al préstamo.");

            if (_libroRepositorio != null)
            {
                var libroBd = _libroRepositorio.ObtenerPorIsbn(prestamo.LibroPrestado.Isbn);
                if (libroBd == null)
                    throw new EntidadNoEncontradaException($"No existe el libro con ISBN '{prestamo.LibroPrestado.Isbn}'.");
                if (!libroBd.Disponible)
                    throw new LibroNoDisponibleException($"El libro '{libroBd.Titulo}' no está disponible para préstamo.");

                prestamo.LibroPrestado.Id = libroBd.Id;
            }

            if (_usuarioRepositorio != null)
            {
                var usuarioBd = _usuarioRepositorio.ObtenerPorDocumento(prestamo.UsuarioPrestatario.Identificacion);
                if (usuarioBd == null)
                    throw new EntidadNoEncontradaException($"No existe el usuario con documento '{prestamo.UsuarioPrestatario.Identificacion}'.");
                if (!usuarioBd.Activo)
                    throw new UsuarioInactivoException($"El usuario '{usuarioBd.Nombre}' se encuentra inactivo.");
            }

            try
            {
                _repositorio.RegistrarPrestamoTransaccional(prestamo);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                throw new DatosInvalidosException("No se pudo registrar el préstamo por una restricción de integridad en SQLite.");
            }
        }

        public bool EliminarPrestamo(int id)
        {
            try
            {
                return _repositorio.Eliminar(id);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                throw new InvalidOperationException("No se puede eliminar el préstamo por restricción de integridad.");
            }
        }

        public List<Prestamo> ObtenerTodos()
        {
            return _repositorio.ObtenerTodos().ToList();
        }

        // Búsquedas (por ID o estado)
        public Prestamo? BuscarPorId(int id)
        {
            return _repositorio.ObtenerPorId(id);
        }

        public List<Prestamo> BuscarPorEstado(EstadoPrestamo estado)
        {
            var todos = _repositorio.ObtenerTodos();
            return estado switch
            {
                EstadoPrestamo.Devuelto => todos.Where(p => p.Estado == EstadoPrestamo.Devuelto).ToList(),
                EstadoPrestamo.Vencido => todos.Where(EsPrestamoVencido).ToList(),
                EstadoPrestamo.Activo => todos.Where(EsPrestamoActivoVigente).ToList(),
                _ => todos.Where(p => p.Estado == estado).ToList()
            };
        }

        // Ordenación (por fecha límite)
        public List<Prestamo> OrdenarPorFechaLimite()
        {
            return _repositorio.ObtenerTodos()
                .OrderBy(p => p.FechaLimite != default ? p.FechaLimite : p.FechaPrestamo.AddDays(7))
                .ToList();
        }

                public bool DevolverPrestamo(int idPrestamo, DateTime? fechaDevolucion = null)
        {
            var prestamo = _repositorio.ObtenerPorId(idPrestamo);
            if (prestamo == null)
                throw new EntidadNoEncontradaException($"No existe un préstamo con ID {idPrestamo}.");

            if (prestamo.Estado == EstadoPrestamo.Devuelto)
                throw new DatosInvalidosException($"El préstamo #{idPrestamo} ya fue devuelto anteriormente.");

            DateTime fechaDev = fechaDevolucion ?? DateTime.Now;

            try
            {
                bool devuelto = _repositorio.DevolverPrestamoTransaccional(idPrestamo, fechaDev);
                if (devuelto && prestamo.LibroPrestado != null)
                {
                    prestamo.LibroPrestado.Disponible = true;
                }
                return devuelto;
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                throw new DatosInvalidosException("No se pudo registrar la devolución por restricción de integridad en SQLite.");
            }
        }

    }
}
