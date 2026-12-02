using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace DistopiaUtopica.Data
{
    public class Database
    {
        private readonly string _connectionString;
        public string DbPath { get; }

        public Database()
        {
            string appDataDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "DistopiaUtopica"
            );
            Directory.CreateDirectory(appDataDir);

            DbPath = Path.Combine(appDataDir, "biblioteca.db");

            var builder = new SqliteConnectionStringBuilder
            {
                DataSource = DbPath,
                Mode = SqliteOpenMode.ReadWriteCreate,
                ForeignKeys = true
            };

            _connectionString = builder.ToString();
        }

        public SqliteConnection GetConnection()
        {
            var connection = new SqliteConnection(_connectionString);
            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        public void Initialize()
        {
            using var connection = GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = """
                PRAGMA foreign_keys = ON;

                CREATE TABLE IF NOT EXISTS libros (
                    id INTEGER PRIMARY KEY,
                    isbn TEXT NOT NULL UNIQUE CHECK(length(trim(isbn)) > 0),
                    titulo TEXT NOT NULL CHECK(length(trim(titulo)) > 0),
                    autor TEXT NOT NULL CHECK(length(trim(autor)) > 0),
                    anio INTEGER NOT NULL CHECK(anio > 0),
                    categoria TEXT NOT NULL DEFAULT 'General' CHECK(length(trim(categoria)) > 0),
                    disponible INTEGER NOT NULL DEFAULT 1 CHECK(disponible IN (0, 1))
                ) STRICT;

                CREATE TABLE IF NOT EXISTS usuarios (
                    id INTEGER PRIMARY KEY,
                    documento TEXT NOT NULL UNIQUE CHECK(length(trim(documento)) > 0),
                    nombre TEXT NOT NULL CHECK(length(trim(nombre)) > 0),
                    correo TEXT NOT NULL DEFAULT '' CHECK(length(trim(correo)) > 0),
                    activo INTEGER NOT NULL DEFAULT 1 CHECK(activo IN (0, 1))
                ) STRICT;

                CREATE TABLE IF NOT EXISTS prestamos (
                    id INTEGER PRIMARY KEY,
                    libro_id INTEGER NOT NULL,
                    usuario_id INTEGER NOT NULL,
                    fecha_prestamo TEXT NOT NULL CHECK(length(trim(fecha_prestamo)) > 0),
                    fecha_limite TEXT NOT NULL CHECK(length(trim(fecha_limite)) > 0),
                    fecha_devolucion TEXT NULL,
                    estado TEXT NOT NULL CHECK(estado IN ('Activo', 'Vencido', 'Devuelto')),
                    FOREIGN KEY (libro_id) REFERENCES libros(id) ON DELETE RESTRICT ON UPDATE CASCADE,
                    FOREIGN KEY (usuario_id) REFERENCES usuarios(id) ON DELETE RESTRICT ON UPDATE CASCADE
                ) STRICT;
                """;

            command.ExecuteNonQuery();
        }
    }
}
