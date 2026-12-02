using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Data.Sqlite;
using DistopiaUtopica.Data;
using system_books.Models;

namespace DistopiaUtopica.Repositories
{
    public class PrestamoRepository : IPrestamoRepository
    {
        private readonly Database _database;

        public PrestamoRepository(Database database)
        {
            _database = database ?? throw new ArgumentNullException(nameof(database));
        }

        public long Crear(Prestamo prestamo)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO prestamos (libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado)
                VALUES ($libro_id, $usuario_id, $fecha_prestamo, $fecha_limite, $fecha_devolucion, $estado)
                RETURNING id;
                """;

            command.Parameters.AddWithValue("$libro_id", prestamo.LibroPrestado.Id);
            command.Parameters.AddWithValue("$usuario_id", ObtenerUsuarioIdPorDocumento(connection, prestamo.UsuarioPrestatario.Identificacion));
            command.Parameters.AddWithValue("$fecha_prestamo", prestamo.FechaPrestamo.ToString("o", CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("$fecha_limite", prestamo.FechaLimite.ToString("o", CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue(
                "$fecha_devolucion",
                prestamo.FechaDevolucion.HasValue ? prestamo.FechaDevolucion.Value.ToString("o", CultureInfo.InvariantCulture) : DBNull.Value
            );
            command.Parameters.AddWithValue("$estado", prestamo.Estado.ToString());

            long nuevoId = Convert.ToInt64(command.ExecuteScalar());
            prestamo.IdPrestamo = (int)nuevoId;
            return nuevoId;
        }

        public IReadOnlyList<Prestamo> ObtenerTodos()
        {
            var prestamos = new List<Prestamo>();
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT
                    p.id,
                    p.fecha_prestamo,
                    p.fecha_limite,
                    p.fecha_devolucion,
                    p.estado,
                    l.id,
                    l.isbn,
                    l.titulo,
                    l.autor,
                    l.anio,
                    l.categoria,
                    l.disponible,
                    u.documento,
                    u.nombre,
                    u.correo,
                    u.activo
                FROM prestamos p
                INNER JOIN libros l ON p.libro_id = l.id
                INNER JOIN usuarios u ON p.usuario_id = u.id
                ORDER BY p.id;
                """;

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                prestamos.Add(MapearPrestamo(reader));
            }
            return prestamos;
        }

        public Prestamo? ObtenerPorId(long id)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT
                    p.id,
                    p.fecha_prestamo,
                    p.fecha_limite,
                    p.fecha_devolucion,
                    p.estado,
                    l.id,
                    l.isbn,
                    l.titulo,
                    l.autor,
                    l.anio,
                    l.categoria,
                    l.disponible,
                    u.documento,
                    u.nombre,
                    u.correo,
                    u.activo
                FROM prestamos p
                INNER JOIN libros l ON p.libro_id = l.id
                INNER JOIN usuarios u ON p.usuario_id = u.id
                WHERE p.id = $id;
                """;
            command.Parameters.AddWithValue("$id", id);

            using var reader = command.ExecuteReader();
            return reader.Read() ? MapearPrestamo(reader) : null;
        }

        public bool Actualizar(Prestamo prestamo)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = """
                UPDATE prestamos
                SET libro_id = $libro_id,
                    usuario_id = $usuario_id,
                    fecha_prestamo = $fecha_prestamo,
                    fecha_limite = $fecha_limite,
                    fecha_devolucion = $fecha_devolucion,
                    estado = $estado
                WHERE id = $id;
                """;

            command.Parameters.AddWithValue("$id", prestamo.IdPrestamo);
            command.Parameters.AddWithValue("$libro_id", prestamo.LibroPrestado.Id);
            command.Parameters.AddWithValue("$usuario_id", ObtenerUsuarioIdPorDocumento(connection, prestamo.UsuarioPrestatario.Identificacion));
            command.Parameters.AddWithValue("$fecha_prestamo", prestamo.FechaPrestamo.ToString("o", CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("$fecha_limite", prestamo.FechaLimite.ToString("o", CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue(
                "$fecha_devolucion",
                prestamo.FechaDevolucion.HasValue ? prestamo.FechaDevolucion.Value.ToString("o", CultureInfo.InvariantCulture) : DBNull.Value
            );
            command.Parameters.AddWithValue("$estado", prestamo.Estado.ToString());

            return command.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(long id)
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM prestamos WHERE id = $id;";
            command.Parameters.AddWithValue("$id", id);

            return command.ExecuteNonQuery() > 0;
        }

        public int ContarTotal()
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM prestamos;";
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public int ContarActivos()
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM prestamos WHERE estado = 'Activo';";
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public long RegistrarPrestamoTransaccional(Prestamo prestamo)
        {
            using var connection = _database.GetConnection();
            using var transaction = connection.BeginTransaction();

            try
            {
                long usuarioId = ObtenerUsuarioIdPorDocumento(connection, prestamo.UsuarioPrestatario.Identificacion, transaction);

                using var insertCmd = connection.CreateCommand();
                insertCmd.Transaction = transaction;
                insertCmd.CommandText = """
                    INSERT INTO prestamos (libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado)
                    VALUES ($libro_id, $usuario_id, $fecha_prestamo, $fecha_limite, $fecha_devolucion, $estado)
                    RETURNING id;
                    """;

                insertCmd.Parameters.AddWithValue("$libro_id", prestamo.LibroPrestado.Id);
                insertCmd.Parameters.AddWithValue("$usuario_id", usuarioId);
                insertCmd.Parameters.AddWithValue("$fecha_prestamo", prestamo.FechaPrestamo.ToString("o", CultureInfo.InvariantCulture));
                insertCmd.Parameters.AddWithValue("$fecha_limite", prestamo.FechaLimite.ToString("o", CultureInfo.InvariantCulture));
                insertCmd.Parameters.AddWithValue(
                    "$fecha_devolucion",
                    prestamo.FechaDevolucion.HasValue ? prestamo.FechaDevolucion.Value.ToString("o", CultureInfo.InvariantCulture) : DBNull.Value
                );
                insertCmd.Parameters.AddWithValue("$estado", prestamo.Estado.ToString());

                long nuevoId = Convert.ToInt64(insertCmd.ExecuteScalar());
                prestamo.IdPrestamo = (int)nuevoId;

                using var updateLibroCmd = connection.CreateCommand();
                updateLibroCmd.Transaction = transaction;
                updateLibroCmd.CommandText = "UPDATE libros SET disponible = 0 WHERE id = $libro_id;";
                updateLibroCmd.Parameters.AddWithValue("$libro_id", prestamo.LibroPrestado.Id);

                if (updateLibroCmd.ExecuteNonQuery() == 0)
                {
                    throw new InvalidOperationException("No se encontró el libro para actualizar su disponibilidad.");
                }

                prestamo.LibroPrestado.Disponible = false;
                transaction.Commit();
                return nuevoId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public bool DevolverPrestamoTransaccional(long prestamoId, DateTime fechaDevolucion)
        {
            using var connection = _database.GetConnection();
            using var transaction = connection.BeginTransaction();

            try
            {
                int libroId;
                using (var selectCmd = connection.CreateCommand())
                {
                    selectCmd.Transaction = transaction;
                    selectCmd.CommandText = "SELECT libro_id FROM prestamos WHERE id = $id;";
                    selectCmd.Parameters.AddWithValue("$id", prestamoId);

                    object? rawLibroId = selectCmd.ExecuteScalar();
                    if (rawLibroId == null || rawLibroId == DBNull.Value)
                    {
                        transaction.Rollback();
                        return false;
                    }
                    libroId = Convert.ToInt32(rawLibroId);
                }

                using (var updatePrestamoCmd = connection.CreateCommand())
                {
                    updatePrestamoCmd.Transaction = transaction;
                    updatePrestamoCmd.CommandText = """
                        UPDATE prestamos
                        SET estado = 'Devuelto', fecha_devolucion = $fecha_devolucion
                        WHERE id = $id;
                        """;
                    updatePrestamoCmd.Parameters.AddWithValue("$id", prestamoId);
                    updatePrestamoCmd.Parameters.AddWithValue("$fecha_devolucion", fechaDevolucion.ToString("o", CultureInfo.InvariantCulture));

                    if (updatePrestamoCmd.ExecuteNonQuery() == 0)
                    {
                        transaction.Rollback();
                        return false;
                    }
                }

                using (var updateLibroCmd = connection.CreateCommand())
                {
                    updateLibroCmd.Transaction = transaction;
                    updateLibroCmd.CommandText = "UPDATE libros SET disponible = 1 WHERE id = $libro_id;";
                    updateLibroCmd.Parameters.AddWithValue("$libro_id", libroId);
                    updateLibroCmd.ExecuteNonQuery();
                }

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        private static long ObtenerUsuarioIdPorDocumento(SqliteConnection connection, string documento, SqliteTransaction? transaction = null)
        {
            using var cmd = connection.CreateCommand();
            if (transaction != null)
            {
                cmd.Transaction = transaction;
            }

            cmd.CommandText = "SELECT id FROM usuarios WHERE documento = $documento;";
            cmd.Parameters.AddWithValue("$documento", documento);

            object? result = cmd.ExecuteScalar();
            if (result == null || result == DBNull.Value)
            {
                throw new InvalidOperationException($"No existe un usuario registrado con documento '{documento}'.");
            }

            return Convert.ToInt64(result);
        }

        private static Prestamo MapearPrestamo(SqliteDataReader reader)
        {
            DateTime fechaPrestamo = DateTime.Parse(reader.GetString(1), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
            DateTime fechaLimite = DateTime.Parse(reader.GetString(2), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
            DateTime? fechaDevolucion = reader.IsDBNull(3)
                ? null
                : DateTime.Parse(reader.GetString(3), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
            EstadoPrestamo estado = Enum.Parse<EstadoPrestamo>(reader.GetString(4), ignoreCase: true);

            var libro = new Libro
            {
                Id = reader.GetInt32(5),
                Isbn = reader.GetString(6),
                Titulo = reader.GetString(7),
                Autor = reader.GetString(8),
                AnioPublicacion = reader.GetInt32(9),
                Categoria = reader.GetString(10),
                Disponible = reader.GetInt32(11) == 1
            };

            var usuario = new Usuario
            {
                Identificacion = reader.GetString(12),
                Nombre = reader.GetString(13),
                Correo = reader.GetString(14),
                Activo = reader.GetInt32(15) == 1
            };

            return new Prestamo(
                reader.GetInt32(0),
                libro,
                usuario,
                fechaPrestamo,
                fechaLimite,
                fechaDevolucion,
                estado
            );
        }
    }
}
