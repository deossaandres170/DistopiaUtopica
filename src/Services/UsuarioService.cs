using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Sqlite;
using DistopiaUtopica.Repositories;
using system_books.Models;

namespace DistopiaUtopica.Services
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _repositorio;

        public UsuarioService(IUsuarioRepository repositorio)
        {
            _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        }

        // KPIs (total y activos resueltos con ExecuteScalar en el repositorio)
        public int ObtenerTotalUsuarios() => _repositorio.ContarTotal();

        public int ObtenerUsuariosActivos() => _repositorio.ContarActivos();

        public int ObtenerUsuariosInactivos() => _repositorio.ObtenerTodos().Count(u => !u.Activo);

        // Operaciones CRUD persistentes
        public void AgregarUsuario(Usuario usuario)
        {
            if (usuario == null)
                throw new DatosInvalidosException("El usuario no puede ser nulo.");
            if (string.IsNullOrWhiteSpace(usuario.Identificacion))
                throw new DatosInvalidosException("El documento/identificación es obligatorio.");
            if (string.IsNullOrWhiteSpace(usuario.Nombre))
                throw new DatosInvalidosException("El nombre del usuario es obligatorio.");

            try
            {
                _repositorio.Crear(usuario);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                throw new DatosInvalidosException($"Ya existe un usuario registrado con el documento '{usuario.Identificacion}'.");
            }
        }

        public bool EliminarUsuario(string documento)
        {
            if (string.IsNullOrWhiteSpace(documento))
                return false;

            var usuario = _repositorio.ObtenerPorDocumento(documento.Trim());
            if (usuario == null)
                return false;

            try
            {
                return _repositorio.Eliminar(usuario.Identificacion.GetHashCode());
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                throw new InvalidOperationException("No se puede eliminar el usuario porque tiene préstamos registrados.");
            }
        }

        public List<Usuario> ObtenerTodos()
        {
            return _repositorio.ObtenerTodos().ToList();
        }

        // Búsquedas (por documento o nombre)
        public Usuario? BuscarPorDocumento(string documento)
        {
            if (string.IsNullOrWhiteSpace(documento))
                return null;

            return _repositorio.ObtenerPorDocumento(documento.Trim());
        }

        public List<Usuario> BuscarPorNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return new List<Usuario>();

            return _repositorio.ObtenerTodos()
                .Where(u => u.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // Ordenación (por nombre)
        public List<Usuario> OrdenarPorNombre()
        {
            return _repositorio.ObtenerTodos()
                .OrderBy(u => u.Nombre)
                .ToList();
        }
    }
}
