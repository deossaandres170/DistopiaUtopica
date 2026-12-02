using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using DistopiaUtopica.Data;
using system_books.Models;

namespace DistopiaUtopica.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly Database _database;

        public UsuarioRepository(Database database)
        {
            _database = database ?? throw new ArgumentNullException(nameof(database));
        }

        public long Crear(Usuario usuario)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO usuarios (documento, nombre, correo, activo)
                VALUES ($documento, $nombre, $correo, $activo)
                RETURNING id;
                """;

            command.Parameters.AddWithValue("$documento", usuario.Identificacion);
            command.Parameters.AddWithValue("$nombre", usuario.Nombre);
            command.Parameters.AddWithValue("$correo", usuario.Correo);
            command.Parameters.AddWithValue("$activo", usuario.Activo ? 1 : 0);

            return Convert.ToInt64(command.ExecuteScalar());
        }

        public IReadOnlyList<Usuario> ObtenerTodos()
        {
            var usuarios = new List<Usuario>();
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT id, documento, nombre, correo, activo FROM usuarios;";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                usuarios.Add(MapearUsuario(reader));
            }
            return usuarios;
        }

        public Usuario? ObtenerPorId(long id)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT id, documento, nombre, correo, activo FROM usuarios WHERE id = $id;";
            command.Parameters.AddWithValue("$id", id);

            using var reader = command.ExecuteReader();
            return reader.Read() ? MapearUsuario(reader) : null;
        }

        public Usuario? ObtenerPorDocumento(string documento)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT id, documento, nombre, correo, activo FROM usuarios WHERE documento = $documento;";
            command.Parameters.AddWithValue("$documento", documento);

            using var reader = command.ExecuteReader();
            return reader.Read() ? MapearUsuario(reader) : null;
        }

        public bool Actualizar(Usuario usuario)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = """
                UPDATE usuarios
                SET nombre = $nombre,
                    correo = $correo,
                    activo = $activo
                WHERE documento = $documento;
                """;

            command.Parameters.AddWithValue("$documento", usuario.Identificacion);
            command.Parameters.AddWithValue("$nombre", usuario.Nombre);
            command.Parameters.AddWithValue("$correo", usuario.Correo);
            command.Parameters.AddWithValue("$activo", usuario.Activo ? 1 : 0);

            return command.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(long id)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM usuarios WHERE id = $id;";
            command.Parameters.AddWithValue("$id", id);

            return command.ExecuteNonQuery() > 0;
        }

        public int ContarTotal()
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM usuarios;";
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public int ContarActivos()
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM usuarios WHERE activo = 1;";
            return Convert.ToInt32(command.ExecuteScalar());
        }

        private static Usuario MapearUsuario(SqliteDataReader reader)
        {
            return new Usuario
            {
                Identificacion = reader.GetString(1),
                Nombre = reader.GetString(2),
                Correo = reader.GetString(3),
                Activo = reader.GetInt32(4) == 1
            };
        }
    }
}
