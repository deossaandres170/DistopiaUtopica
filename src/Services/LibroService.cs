using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Sqlite;
using DistopiaUtopica.Repositories;
using system_books.Models;

namespace DistopiaUtopica.Services
{
    public class LibroService
    {
        private readonly ILibroRepository _repositorio;

        public LibroService(ILibroRepository repositorio)
        {
            _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        }

        // KPIs (total y disponibles resueltos con ExecuteScalar en el repositorio)
        public int ObtenerTotalLibros() => _repositorio.ContarTotal();

        public int ObtenerLibrosDisponibles() => _repositorio.ContarDisponibles();

        public int ObtenerLibrosPrestados() => _repositorio.ObtenerTodos().Count(l => !l.Disponible);

        // Operaciones CRUD persistentes
        public void AgregarLibro(Libro libro)
        {
            if (libro == null)
                throw new DatosInvalidosException("El libro no puede ser nulo.");
            if (string.IsNullOrWhiteSpace(libro.Isbn))
                throw new DatosInvalidosException("El ISBN es obligatorio.");
            if (string.IsNullOrWhiteSpace(libro.Titulo))
                throw new DatosInvalidosException("El título es obligatorio.");
            if (string.IsNullOrWhiteSpace(libro.Autor))
                throw new DatosInvalidosException("El autor es obligatorio.");
            if (libro.AnioPublicacion <= 0)
                throw new DatosInvalidosException("El año de publicación debe ser mayor que cero.");

            try
            {
                _repositorio.Crear(libro);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                throw new DatosInvalidosException($"Ya existe un libro registrado con el ISBN '{libro.Isbn}'.");
            }
        }

        public bool EliminarLibro(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
                return false;

            var libro = BuscarPorIsbn(isbn);
            if (libro == null)
                return false;

            try
            {
                return _repositorio.Eliminar(libro.Id);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                throw new InvalidOperationException("No se puede eliminar el libro porque tiene préstamos asociados.");
            }
        }

        public List<Libro> ObtenerTodos()
        {
            return _repositorio.ObtenerTodos().ToList();
        }

        // Búsquedas (por ISBN, título o autor)
        public Libro? BuscarPorIsbn(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
                return null;

            var directo = _repositorio.ObtenerPorIsbn(isbn.Trim());
            if (directo != null)
                return directo;

            return _repositorio.ObtenerTodos()
                .FirstOrDefault(l => l.Isbn.Equals(isbn.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public List<Libro> BuscarPorTitulo(string titulo)
        {
            if (string.IsNullOrWhiteSpace(titulo))
                return new List<Libro>();

            return _repositorio.ObtenerTodos()
                .Where(l => l.Titulo.Contains(titulo, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Libro> BuscarPorAutor(string autor)
        {
            if (string.IsNullOrWhiteSpace(autor))
                return new List<Libro>();

            return _repositorio.ObtenerTodos()
                .Where(l => l.Autor.Contains(autor, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // Ordenación (por título o año)
        public List<Libro> OrdenarPorTitulo()
        {
            return _repositorio.ObtenerTodos()
                .OrderBy(l => l.Titulo)
                .ToList();
        }

        public List<Libro> OrdenarPorAnio()
        {
            return _repositorio.ObtenerTodos()
                .OrderBy(l => l.AnioPublicacion)
                .ToList();
        }
    }
}
