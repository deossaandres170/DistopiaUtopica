using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using DistopiaUtopica.Data;
using system_books.Models;

namespace DistopiaUtopica.Repositories
{
    public class LibroRepository : ILibroRepository
    {
        private readonly Database _database;

        public LibroRepository(Database database)
        {
            _database = database ?? throw new ArgumentNullException(nameof(database));
        }

        public long Crear(Libro libro)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO libros (isbn, titulo, autor, anio, categoria, disponible)
                VALUES ($isbn, $titulo, $autor, $anio, $categoria, $disponible)
                RETURNING id;
                """;

            command.Parameters.AddWithValue("$isbn", libro.Isbn);
            command.Parameters.AddWithValue("$titulo", libro.Titulo);
            command.Parameters.AddWithValue("$autor", libro.Autor);
            command.Parameters.AddWithValue("$anio", libro.AnioPublicacion);
            command.Parameters.AddWithValue("$categoria", string.IsNullOrWhiteSpace(libro.Categoria) ? "General" : libro.Categoria);
            command.Parameters.AddWithValue("$disponible", libro.Disponible ? 1 : 0);

            long nuevoId = Convert.ToInt64(command.ExecuteScalar());
            libro.Id = (int)nuevoId;
            return nuevoId;
        }

        public IReadOnlyList<Libro> ObtenerTodos()
        {
            var libros = new List<Libro>();
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT id, isbn, titulo, autor, anio, categoria, disponible FROM libros;";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                libros.Add(MapearLibro(reader));
            }
            return libros;
        }

        public Libro? ObtenerPorId(long id)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT id, isbn, titulo, autor, anio, categoria, disponible FROM libros WHERE id = $id;";
            command.Parameters.AddWithValue("$id", id);

            using var reader = command.ExecuteReader();
            return reader.Read() ? MapearLibro(reader) : null;
        }

        public Libro? ObtenerPorIsbn(string isbn)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT id, isbn, titulo, autor, anio, categoria, disponible FROM libros WHERE isbn = $isbn;";
            command.Parameters.AddWithValue("$isbn", isbn);

            using var reader = command.ExecuteReader();
            return reader.Read() ? MapearLibro(reader) : null;
        }

        public bool Actualizar(Libro libro)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = """
                UPDATE libros
                SET isbn = $isbn,
                    titulo = $titulo,
                    autor = $autor,
                    anio = $anio,
                    categoria = $categoria,
                    disponible = $disponible
                WHERE id = $id;
                """;

            command.Parameters.AddWithValue("$id", libro.Id);
            command.Parameters.AddWithValue("$isbn", libro.Isbn);
            command.Parameters.AddWithValue("$titulo", libro.Titulo);
            command.Parameters.AddWithValue("$autor", libro.Autor);
            command.Parameters.AddWithValue("$anio", libro.AnioPublicacion);
            command.Parameters.AddWithValue("$categoria", string.IsNullOrWhiteSpace(libro.Categoria) ? "General" : libro.Categoria);
            command.Parameters.AddWithValue("$disponible", libro.Disponible ? 1 : 0);

            return command.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(long id)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM libros WHERE id = $id;";
            command.Parameters.AddWithValue("$id", id);

            return command.ExecuteNonQuery() > 0;
        }

        public int ContarTotal()
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM libros;";
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public int ContarDisponibles()
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM libros WHERE disponible = 1;";
            return Convert.ToInt32(command.ExecuteScalar());
        }

        private static Libro MapearLibro(SqliteDataReader reader)
        {
            return new Libro
            {
                Id = reader.GetInt32(0),
                Isbn = reader.GetString(1),
                Titulo = reader.GetString(2),
                Autor = reader.GetString(3),
                AnioPublicacion = reader.GetInt32(4),
                Categoria = reader.GetString(5),
                Disponible = reader.GetInt32(6) == 1
            };
        }
    }
}
