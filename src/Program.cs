using System;
using System.Collections.Generic;
using system_books.Models;
using DistopiaUtopica.Services; // Ajusta si usaste otro namespace en tu carpeta Services
using DistopiaUtopica.Data;
using DistopiaUtopica.Repositories;
using Microsoft.Data.Sqlite;


namespace system_books
{
    class Program
    {
        private static readonly Database _database = new Database();
        private static readonly ILibroRepository _libroRepository = new LibroRepository(_database);
        private static readonly IUsuarioRepository _usuarioRepository = new UsuarioRepository(_database);
        private static readonly IPrestamoRepository _prestamoRepository = new PrestamoRepository(_database);

        private static readonly LibroService _libroService = new LibroService(_libroRepository);
        private static readonly UsuarioService _usuarioService = new UsuarioService(_usuarioRepository);
        private static readonly PrestamoService _prestamoService = new PrestamoService(_prestamoRepository, _libroRepository, _usuarioRepository);
        static void Main(string[] args)
        {
            try
            {
                _database.Initialize();
                MenuPrincipal();
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                Console.WriteLine($"Error de restricción en la base de datos SQLite (código 19): {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error controlado en la aplicación: {ex.Message}");
            }
        }

        static void MensajeVolverMenuAnterior()
        {
            Console.WriteLine("Regresando Al Menú Anterior...");
        }
        static void Default()
        {
            Console.WriteLine("Opción no válida. Inténtalo de nuevo.");
        }
                static string LeerTexto(string mensaje)
        {
            Console.Write(mensaje);
            return (Console.ReadLine() ?? string.Empty).Trim();
        }

        static int LeerEntero(string mensaje, int porDefecto = -1)
        {
            Console.Write(mensaje);
            string entrada = (Console.ReadLine() ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(entrada) && porDefecto != -1)
                return porDefecto;

            return int.TryParse(entrada, out int valor) ? valor : -1;
        }

        static void MostrarError(Exception ex)
        {
            if (ex is SqliteException sqliteEx && sqliteEx.SqliteErrorCode == 19)
                Console.WriteLine("Error de restricción en SQLite (código 19): registro duplicado o restricción de integridad.");
            else
                Console.WriteLine($"Aviso controlado: {ex.Message}");
        }

        static void RegistrarLibro()
        {
            try
            {
                string isbn = LeerTexto("ISBN: ");
                string titulo = LeerTexto("Título: ");
                string autor = LeerTexto("Autor: ");
                int anio = LeerEntero("Año: ");
                string categoria = LeerTexto("Categoría (Enter para 'General'): ");
                if (string.IsNullOrWhiteSpace(categoria)) categoria = "General";

                _libroService.AgregarLibro(new Libro(isbn, titulo, autor, anio, categoria));
                Console.WriteLine("Libro registrado correctamente.");
            }
            catch (Exception ex) { MostrarError(ex); }
        }

                static void ListarTodos()
        {
            try
            {
                var libros = _libroService.ObtenerTodos();
                Console.WriteLine($"\n--- TODOS LOS LIBROS ({libros.Count}) ---");
                if (libros.Count == 0)
                {
                    Console.WriteLine("No hay libros registrados.");
                    return;
                }

                foreach (var l in libros)
                {
                    Console.WriteLine($"[ID: {l.Id}] {l.ResumenCorto()} | Disponible: {(l.Disponible ? "Sí" : "No")}");
                }
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }


                static void ListarDisponibles()
        {
            try
            {
                var libros = _libroService.ObtenerTodos().FindAll(l => l.Disponible);
                Console.WriteLine($"\n--- LIBROS DISPONIBLES ({libros.Count}) ---");
                if (libros.Count == 0)
                {
                    Console.WriteLine("No hay libros disponibles.");
                    return;
                }

                foreach (var l in libros)
                {
                    Console.WriteLine($"[ID: {l.Id}] {l.ResumenCorto()}");
                }
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        static void ListarLibrosPrestados()
        {
            try
            {
                var libros = _libroService.ObtenerTodos().FindAll(l => !l.Disponible);
                Console.WriteLine($"\n--- LIBROS PRESTADOS ({libros.Count}) ---");
                if (libros.Count == 0)
                {
                    Console.WriteLine("No hay libros prestados.");
                    return;
                }

                foreach (var l in libros)
                {
                    Console.WriteLine($"[ID: {l.Id}] {l.ResumenCorto()}");
                }
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        static void VerDetallePorID()
        {
            try
            {
                string isbn = LeerTexto("ISBN: ");
                var libro = _libroService.BuscarPorIsbn(isbn);
                Console.WriteLine(libro != null ? libro.DetalleCompleto() : "Libro no encontrado.");
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        static void EditarTitulo()
        {
            try
            {
                var libro = _libroService.BuscarPorIsbn(LeerTexto("ISBN del libro: "));
                if (libro == null) { Console.WriteLine("Libro no encontrado."); return; }
                string nuevo = LeerTexto("Nuevo título: ");
                if (!string.IsNullOrWhiteSpace(nuevo)) libro.Titulo = nuevo;
                Console.WriteLine(_libroRepository.Actualizar(libro) ? "Título actualizado." : "No se pudo actualizar.");
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        static void EditarAutor()
        {
            try
            {
                var libro = _libroService.BuscarPorIsbn(LeerTexto("ISBN del libro: "));
                if (libro == null) { Console.WriteLine("Libro no encontrado."); return; }
                string nuevo = LeerTexto("Nuevo autor: ");
                if (!string.IsNullOrWhiteSpace(nuevo)) libro.Autor = nuevo;
                Console.WriteLine(_libroRepository.Actualizar(libro) ? "Autor actualizado." : "No se pudo actualizar.");
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        static void EditarAño()
        {
            try
            {
                var libro = _libroService.BuscarPorIsbn(LeerTexto("ISBN del libro: "));
                if (libro == null) { Console.WriteLine("Libro no encontrado."); return; }
                int nuevoAnio = LeerEntero("Nuevo año: ", libro.AnioPublicacion);
                string nuevaCat = LeerTexto("Nueva categoría (Enter para mantener): ");
                if (nuevoAnio > 0) libro.AnioPublicacion = nuevoAnio;
                if (!string.IsNullOrWhiteSpace(nuevaCat)) libro.Categoria = nuevaCat;
                Console.WriteLine(_libroRepository.Actualizar(libro) ? "Libro actualizado." : "No se pudo actualizar.");
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        static void EliminarLibro()
        {
            try
            {
                string isbn = LeerTexto("ISBN del libro a eliminar: ");
                Console.WriteLine(_libroService.EliminarLibro(isbn) ? "Libro eliminado." : "No se encontró el libro.");
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        static void RegistrarUsuario()
        {
            try
            {
                string doc = LeerTexto("Documento: ");
                string nombre = LeerTexto("Nombre: ");
                string correo = LeerTexto("Correo: ");
                _usuarioService.AgregarUsuario(new Usuario(doc, nombre, correo));
                Console.WriteLine("Usuario registrado correctamente.");
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        static void ListarUsuarios()
        {
            try
            {
                foreach (var u in _usuarioService.ObtenerTodos())
                    Console.WriteLine($"{u.ResumenCorto()} | Activo: {(u.Activo ? "Sí" : "No")}");
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        static void VerdDetalleUsuarioPorID()
        {
            try
            {
                var u = _usuarioService.BuscarPorDocumento(LeerTexto("Documento: "));
                Console.WriteLine(u != null ? u.DetalleCompleto() : "Usuario no encontrado.");
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        static void EditarNombre()
        {
            try
            {
                var u = _usuarioService.BuscarPorDocumento(LeerTexto("Documento: "));
                if (u == null) { Console.WriteLine("Usuario no encontrado."); return; }
                string nuevo = LeerTexto("Nuevo nombre: ");
                if (!string.IsNullOrWhiteSpace(nuevo)) u.Nombre = nuevo;
                Console.WriteLine(_usuarioRepository.Actualizar(u) ? "Nombre actualizado." : "No se pudo actualizar.");
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        static void EditarContacto()
        {
            try
            {
                var u = _usuarioService.BuscarPorDocumento(LeerTexto("Documento: "));
                if (u == null) { Console.WriteLine("Usuario no encontrado."); return; }
                string nuevo = LeerTexto("Nuevo correo: ");
                if (!string.IsNullOrWhiteSpace(nuevo)) u.Correo = nuevo;
                Console.WriteLine(_usuarioRepository.Actualizar(u) ? "Correo actualizado." : "No se pudo actualizar.");
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        static void ActivarDesactivar()
        {
            try
            {
                var u = _usuarioService.BuscarPorDocumento(LeerTexto("Documento: "));
                if (u == null) { Console.WriteLine("Usuario no encontrado."); return; }
                u.Activo = !u.Activo;
                Console.WriteLine(_usuarioRepository.Actualizar(u) ? $"Estado cambiado a {(u.Activo ? "Activo" : "Inactivo")}." : "No se pudo actualizar.");
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        static void EliminarUsuario()
        {
            try
            {
                string doc = LeerTexto("Documento del usuario a eliminar: ");
                using var conn = _database.GetConnection();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT id FROM usuarios WHERE documento = $doc;";
                cmd.Parameters.AddWithValue("$doc", doc);
                object? rawId = cmd.ExecuteScalar();
                if (rawId == null || rawId == DBNull.Value) { Console.WriteLine("Usuario no encontrado."); return; }
                Console.WriteLine(_usuarioRepository.Eliminar(Convert.ToInt64(rawId)) ? "Usuario eliminado." : "No se pudo eliminar.");
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        static void CrearPrestamo()
        {
            try
            {
                string isbn = LeerTexto("ISBN del libro: ");
                string doc = LeerTexto("Documento del usuario: ");
                int dias = LeerEntero("Días de préstamo (Enter para 7): ", 7);
                if (dias <= 0) dias = 7;

                var libro = _libroService.BuscarPorIsbn(isbn) ?? throw new EntidadNoEncontradaException("Libro no encontrado.");
                var usuario = _usuarioService.BuscarPorDocumento(doc) ?? throw new EntidadNoEncontradaException("Usuario no encontrado.");
                var inicio = DateTime.Now;
                var prestamo = new Prestamo(0, libro, usuario, inicio, inicio.AddDays(dias), null, EstadoPrestamo.Activo);

                _prestamoService.AgregarPrestamo(prestamo);
                Console.WriteLine($"Préstamo #{prestamo.IdPrestamo} creado.");
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        static void PrestamosListarTodos()
        {
            try
            {
                foreach (var p in _prestamoService.ObtenerTodos())
                    Console.WriteLine($"ID: {p.IdPrestamo} | {p.LibroPrestado.Titulo} -> {p.UsuarioPrestatario.Nombre} | {p.Estado}");
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        static void PrestamosListarActivos()
        {
            try
            {
                foreach (var p in _prestamoService.BuscarPorEstado(EstadoPrestamo.Activo))
                    Console.WriteLine($"ID: {p.IdPrestamo} | {p.LibroPrestado.Titulo} -> {p.UsuarioPrestatario.Nombre} | Límite: {p.FechaLimite:yyyy-MM-dd}");
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        static void PreestamosListarCerrados()
        {
            try
            {
                foreach (var p in _prestamoService.BuscarPorEstado(EstadoPrestamo.Devuelto))
                    Console.WriteLine($"ID: {p.IdPrestamo} | {p.LibroPrestado.Titulo} -> {p.UsuarioPrestatario.Nombre} | Devuelto");
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        static void VerDetallePrestamoPorID()
        {
            try
            {
                var p = _prestamoService.BuscarPorId(LeerEntero("ID del préstamo: "));
                Console.WriteLine(p != null ? p.DetalleCompleto() : "Préstamo no encontrado.");
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        static void RegistrarDevolucion()
        {
            try
            {
                int id = LeerEntero("ID del préstamo a devolver: ");
                Console.WriteLine(_prestamoService.DevolverPrestamo(id, DateTime.Now) ? "Devolución registrada." : "No se pudo devolver.");
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        static void ElliminarPrestamo()
        {
            try
            {
                int id = LeerEntero("ID del préstamo a eliminar: ");
                Console.WriteLine(_prestamoService.EliminarPrestamo(id) ? "Préstamo eliminado." : "No se pudo eliminar.");
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        static void BuscarLibro()
        {
            try
            {
                string isbn = LeerTexto("Ingrese el ISBN: ");
                var libro = _libroService.BuscarPorIsbn(isbn);
                Console.WriteLine(libro != null ? libro.DetalleCompleto() : $"No se encontró libro con ISBN '{isbn}'.");
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        static void BuscarUsuario()
        {
            try
            {
                string documento = LeerTexto("Ingrese el número de documento: ");
                var usuario = _usuarioService.BuscarPorDocumento(documento);
                Console.WriteLine(usuario != null ? usuario.DetalleCompleto() : $"No se encontró usuario con documento '{documento}'.");
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        static void Reportes()
        {
            Console.WriteLine("\n==================================================");
            Console.WriteLine(" REPORTES Y ESTADÍSTICAS DEL SISTEMA ");
            Console.WriteLine("==================================================");
            Console.WriteLine($"Libros    -> Total: {_libroService.ObtenerTotalLibros()} | Disponibles: {_libroService.ObtenerLibrosDisponibles()} | Prestados: {_libroService.ObtenerLibrosPrestados()}");
            Console.WriteLine($"Usuarios  -> Total: {_usuarioService.ObtenerTotalUsuarios()} | Activos: {_usuarioService.ObtenerUsuariosActivos()} | Inactivos: {_usuarioService.ObtenerUsuariosInactivos()}");
            Console.WriteLine($"Préstamos -> Total: {_prestamoService.ObtenerTotalPrestamos()} | Activos: {_prestamoService.ObtenerPrestamosActivos()} | Vencidos: {_prestamoService.ObtenerPrestamosVencidos()} | Devueltos: {_prestamoService.ObtenerPrestamosDevueltos()}");
            Console.WriteLine($"Promedio días de préstamo: {_prestamoService.ObtenerPromedioDiasPrestamo():F1} días");
        }
        static void GuardarDatos()
        {
            Console.WriteLine($"Los datos ya se guardan automáticamente en SQLite ({_database.DbPath}).");
        }

        static void CargarDatos()
        {
            _database.Initialize();
            Console.WriteLine($"Datos sincronizados desde SQLite ({_database.DbPath}).");
        }

        static void ReiniciarDatos()
        {
            try
            {
                using var conn = _database.GetConnection();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    PRAGMA foreign_keys = OFF;
                    DELETE FROM prestamos;
                    DELETE FROM usuarios;
                    DELETE FROM libros;
                    DELETE FROM sqlite_sequence WHERE name IN ('prestamos', 'usuarios', 'libros');
                    PRAGMA foreign_keys = ON;";
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }


        static int LeerOpcion()
        {
            string? entrada = Console.ReadLine()?.Trim();
            if (int.TryParse(entrada, out int opcion))
            {
                return opcion;
            }

            return -1;
        }
        static void MenuPrincipal()
        {
            int Opcion;
            do
            {
                Console.WriteLine("\n--- MENÚ PRINCIPAL ---");
                Console.WriteLine("1. Libros");
                Console.WriteLine("2. Usuarios");
                Console.WriteLine("3. Préstamos");
                Console.WriteLine("4. Búsquedas y reportes");
                Console.WriteLine("5. Guardar / Cargar datos");
                Console.WriteLine("6. Salir");
                Console.WriteLine("7. Ejecutar Pruebas de Objetos (Evidencia EV07)");
                Console.WriteLine("8. Ejecutar Pruebas de Servicios, List<T>, KPIs y Array vs List (Evidencia EV08)");
                Console.Write("Selecciona una opción: ");

                Opcion = LeerOpcion();

                switch (Opcion)
                {
                    case 1:
                        Console.WriteLine("Has seleccionado: Ver libros");
                        do
                        {
                            Console.WriteLine("\n--- MENÚ LIBROS ---");
                            Console.WriteLine("0. Volver Al Menú Anterior");
                            Console.WriteLine("1. Registrar Libro");
                            Console.WriteLine("2. Listar Libros");
                            Console.WriteLine("3. Ver detalle (por ID/ISBN)");
                            Console.WriteLine("4. Actualizar libro");
                            Console.WriteLine("5. Eliminar libro");
                            Console.Write("Selecciona una opción: ");
                            Opcion = LeerOpcion();

                            switch (Opcion)
                            {
                                case 0:
                                    MensajeVolverMenuAnterior();
                                    break;
                                case 1:
                                    RegistrarLibro();
                                    break;
                                case 2:
                                    Console.WriteLine("Has seleccionado: Listar Libros");
                                    do
                                    {
                                        Console.WriteLine("\n--- LISTAR LIBROS ---");
                                        Console.WriteLine("1. Volver Al Menú Anterior");
                                        Console.WriteLine("2. Listar todos");
                                        Console.WriteLine("3. Listar disponibles");
                                        Console.WriteLine("4. Listar prestados");
                                        Console.Write("Selecciona una opción: ");

                                        Opcion = LeerOpcion();

                                        switch (Opcion)
                                        {
                                            case 1:
                                                Console.WriteLine("Regresando Al Menú Anterior...");
                                                break;
                                            case 2:
                                                ListarTodos();
                                                break;
                                            case 3:
                                                ListarDisponibles();
                                                break;
                                            case 4:
                                                ListarLibrosPrestados();
                                                break;
                                            default:
                                                Default();
                                                break;
                                        }
                                    } while (Opcion != 1);
                                    break;
                                case 3:
                                    VerDetallePorID();
                                    break;
                                case 4:
                                    Console.WriteLine("Has seleccionado: Actualizar libro");
                                    do
                                    {
                                        Console.WriteLine("\n--- ACTUALIZAR LIBRO ---");
                                        Console.WriteLine("1. Volver Al Menú Anterior");
                                        Console.WriteLine("2. Editar Título");
                                        Console.WriteLine("3. Editar Autor");
                                        Console.WriteLine("4. Editar Año / Categoria");
                                        Console.Write("Selecciona una opción: ");
                                        Opcion = LeerOpcion();

                                        switch (Opcion)
                                        {
                                            case 1:
                                                MensajeVolverMenuAnterior();
                                                break;
                                            case 2:
                                                EditarTitulo();
                                                break;
                                            case 3:
                                                EditarAutor();
                                                break;
                                            case 4:
                                                EditarAño();
                                                break;
                                            default:
                                                Default();
                                                break;
                                        }
                                    } while (Opcion != 1);
                                    break;
                                case 5:
                                    EliminarLibro();
                                    Console.Write("¿Estás seguro de que deseas eliminar el libro? (s/n): ");
                                    string ConfirmacionEliminarLibro = Console.ReadLine();
                                    if (ConfirmacionEliminarLibro.Trim().ToLower() == "s")
                                    {
                                        Console.WriteLine("Eliminación de libro exitosa");
                                        break;
                                    }
                                    else if (ConfirmacionEliminarLibro.Trim().ToLower() == "n")
                                    {
                                        Console.WriteLine("Se cancelo la eliminación del libro");
                                        break;
                                    }
                                    else
                                    {
                                        Console.WriteLine("Opción no válida. Regresando al menú...");
                                        Opcion = 1;
                                        break;
                                    }
                                default:
                                    Default();
                                    break;
                            }
                        } while (Opcion != 0);
                        break;
                    case 2:
                        Console.WriteLine("Has seleccionado: Ver usuarios");
                        do
                        {
                            Console.WriteLine("\n--- MENÚ USUARIOS ---");
                            Console.WriteLine("0. Volver Al Menú Anterior");
                            Console.WriteLine("1. Registrar usuario");
                            Console.WriteLine("2. Listar usuarios");
                            Console.WriteLine("3. Ver detalle de usuario (por ID/ documento)");
                            Console.WriteLine("4. Actualizar usuario");
                            Console.WriteLine("5. Eliminar usuario");
                            Console.Write("Selecciona una opción: ");
                            Opcion = LeerOpcion();

                            switch (Opcion)
                            {
                                case 0:
                                    MensajeVolverMenuAnterior();
                                    break;
                                case 1:
                                    RegistrarUsuario();
                                    break;
                                case 2:
                                    ListarUsuarios();
                                    break;
                                case 3:
                                    VerdDetalleUsuarioPorID();
                                    break;
                                case 4:
                                    Console.WriteLine("Has seleccionado: Actualizar Usuario");
                                    do
                                    {
                                        Console.WriteLine("\n--- ACTUALIZAR USUARIO ---");
                                        Console.WriteLine("1. Volver Al Menú Anterior");
                                        Console.WriteLine("2. Editar Nombre");
                                        Console.WriteLine("3. Editar Contacto");
                                        Console.WriteLine("4. Activar / Desactivar ");
                                        Console.Write("Selecciona una opción: ");
                                        Opcion = LeerOpcion();

                                        switch (Opcion)
                                        {
                                            case 1:
                                                MensajeVolverMenuAnterior();
                                                break;
                                            case 2:
                                                EditarNombre();
                                                break;
                                            case 3:
                                                EditarContacto();
                                                break;
                                            case 4:
                                                ActivarDesactivar();
                                                break;
                                            default:
                                                Default();
                                                break;
                                        }
                                    } while (Opcion != 1);
                                    break;
                                case 5:
                                    EliminarUsuario();
                                    Console.Write("¿Estás seguro de que deseas eliminar al usuario? (s/n): ");
                                    string ConfirmacionEliminarUsuario = Console.ReadLine();
                                    if (ConfirmacionEliminarUsuario.Trim().ToLower() == "s")
                                    {
                                        Console.WriteLine("Eliminación de usuario exitosa");
                                        break;
                                    }
                                    else if (ConfirmacionEliminarUsuario.Trim().ToLower() == "n")
                                    {
                                        Console.WriteLine("Se cancelo la eliminación del usuario");
                                        break;
                                    }
                                    else
                                    {
                                        Console.WriteLine("Opción no válida. Regresando al menú...");
                                        Opcion = 1;
                                        break;
                                    }
                                default:
                                    Default();
                                    break;
                            }
                        } while (Opcion != 0);
                        break;
                    case 3:
                        Console.WriteLine("Has seleccionado: Prestamos");
                        do
                        {
                            Console.WriteLine("\n--- MENÚ PRESTAMOS ---");
                            Console.WriteLine("0. Volver Al Menú Anterior");
                            Console.WriteLine("1. Crear Préstamo");
                            Console.WriteLine("2. Listar Préstamo");
                            Console.WriteLine("3. Ver detalle del Préstamo (por ID)");
                            Console.WriteLine("4. Registrar Devolución");
                            Console.WriteLine("5. Eliminar Préstamo");
                            Console.Write("Selecciona una opción: ");
                            Opcion = LeerOpcion();

                            switch (Opcion)
                            {
                                case 0:
                                    MensajeVolverMenuAnterior();
                                    break;
                                case 1:
                                    CrearPrestamo();
                                    break;
                                case 2:

                                    Console.WriteLine("Has seleccionado: Listar Préstamo");

                                    do
                                    {
                                        Console.WriteLine("\n--- LISTAR PRESTAMO ---");
                                        Console.WriteLine("1. Volver Al Menú Anterior");
                                        Console.WriteLine("2. Listar Todos");
                                        Console.WriteLine("3. Listar Activos");
                                        Console.WriteLine("4. Listar Cerrados (devueltos) ");
                                        Console.Write("Selecciona una opción: ");
                                        Opcion = LeerOpcion();

                                        switch (Opcion)
                                        {
                                            case 1:
                                                MensajeVolverMenuAnterior();
                                                break;
                                            case 2:
                                                PrestamosListarTodos();
                                                break;
                                            case 3:
                                                PrestamosListarActivos();
                                                break;
                                            case 4:
                                                PreestamosListarCerrados();
                                                break;
                                            default:
                                                Default();
                                                break;
                                        }
                                    } while (Opcion != 1);
                                    break;
                                case 3:
                                    VerDetallePrestamoPorID();
                                    break;
                                case 4:
                                    RegistrarDevolucion();
                                    break;
                                case 5:
                                    Console.Write("¿Estás seguro de que deseas eliminar el prestamo? (s/n): ");
                                    string ConfirmacionEliminacionPrestamo = Console.ReadLine();
                                    if (ConfirmacionEliminacionPrestamo.Trim().ToLower() == "s")
                                    {
                                        ElliminarPrestamo();
                                        Console.WriteLine("EL prestamo se elimino con exito...");
                                        break;
                                    }
                                    else if (ConfirmacionEliminacionPrestamo.Trim().ToLower() == "n")
                                    {
                                        Console.WriteLine("Se cancelo la eliminación de el prestamo...");
                                        break;
                                    }
                                    else
                                    {
                                        Console.WriteLine("Opción no válida. Regresando al menú...");
                                        Opcion = 1;
                                        break;
                                    }

                                default:
                                    Default();
                                    break;
                            }
                        } while (Opcion != 0);
                        break;
                    case 4:
                        Console.WriteLine("Has seleccionado: Búsquedas y reportes");
                        do
                        {
                            Console.WriteLine("\n--- BÚSQUEDAS Y REPORTES ---");
                            Console.WriteLine("0. Volver Al Menú Anterior");
                            Console.WriteLine("1. Buscar Libro");
                            Console.WriteLine("2. Buscar usuario");
                            Console.WriteLine("3. Reportes");
                            Console.Write("Selecciona una opción: ");
                            Opcion = LeerOpcion();

                            switch (Opcion)
                            {
                                case 0:
                                    MensajeVolverMenuAnterior();
                                    break;
                                case 1:
                                    BuscarLibro();
                                    break;
                                case 2:
                                    BuscarUsuario();
                                    break;
                                case 3:
                                    Reportes();
                                    break;
                                default:
                                    Default();
                                    break;
                            }
                        } while (Opcion != 0);
                        break;
                    case 5:
                        Console.WriteLine("Has seleccionado: Guardar / Cargar datos");
                        do
                        {
                            Console.WriteLine("\n--- GUARDAR Y CARGAR DATOS ---");
                            Console.WriteLine("0. Volver Al Menú Anterior");
                            Console.WriteLine("1. Guardar Datos");
                            Console.WriteLine("2. Cargar Datos");
                            Console.WriteLine("3. Reiniciar datos");
                            Console.Write("Selecciona una opción: ");
                            Opcion = LeerOpcion();

                            switch (Opcion)
                            {
                                case 0:
                                    MensajeVolverMenuAnterior();
                                    break;
                                case 1:
                                    GuardarDatos();
                                    break;
                                case 2:
                                    CargarDatos();
                                    break;
                                case 3:
                                    Console.Write("¿Estás seguro de que deseas Reiniciar datos (vaciar todo)? (s/n): ");
                                    string ConfirmacionVaciar = Console.ReadLine();
                                    if (ConfirmacionVaciar.Trim().ToLower() == "s")
                                    {
                                        ReiniciarDatos();
                                        Console.WriteLine("Vaciado Exitoso...");
                                        break;
                                    }
                                    else if (ConfirmacionVaciar.Trim().ToLower() == "n")
                                    {
                                        Console.WriteLine("Se cancelo el vaciado...");
                                        break;
                                    }
                                    else
                                    {
                                        Console.WriteLine("Opción no válida. Regresando al menú...");
                                        Opcion = 1;
                                        break;
                                    }

                                default:
                                    Default();
                                    break;
                            }
                        } while (Opcion != 0);
                        break;
                    case 6:
                        Console.Write("¿Deseas guardar los cambios antes de salir ? (s/n): ");
                        string ConfirmacionSalir = Console.ReadLine();
                        if (ConfirmacionSalir.Trim().ToLower() == "s")
                        {
                            Console.WriteLine("Guardado exitoso...");
                            Console.WriteLine("Saliendo del programa...");
                            break;
                        }
                        else if (ConfirmacionSalir.Trim().ToLower() == "n")
                        {
                            Console.WriteLine(" No se guardaron los cambios de la aplicación...");
                            Console.WriteLine("Saliendo del programa...");
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Opción no válida. Regresando al menú...");
                            Opcion = 1;
                            break;
                        }
                    case 7:
                        // Llamamos al método con los objetos de prueba de la EV07
                        EjecutarPruebasEV07();
                        break;
                    case 8:
                        // Llamamos al método con las pruebas de Services, List<T>, KPIs y Array vs List de la EV08
                        EjecutarPruebasEV08();
                        break;
                    default:
                        Default();
                        break;
                }
            } while (Opcion != 6);
        }
        // --- MÉTODO CON LAS PRUEBAS OBLIGATORIAS DE LA EV07 ---
        static void EjecutarPruebasEV07()
        {
            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine(" PRUEBAS DE OBJETOS Y MODELOS (EV07) ");
            Console.WriteLine("==================================================\n");

            // 1. Crear 2 Libros con categoría
            var libro1 = new Libro("978-0132350884", "Clean Code", "Robert C. Martin", 2008, "Programación");
            var libro2 = new Libro("978-0201616224", "The Pragmatic Programmer", "Andrew Hunt", 1999, "Ingeniería de Software");

            Console.WriteLine("--- LIBROS DE PRUEBA ---");
            Console.WriteLine(libro1.ResumenCorto());
            Console.WriteLine(libro1.DetalleCompleto());
            Console.WriteLine(libro2.ResumenCorto());
            Console.WriteLine(libro2.DetalleCompleto());

            // 2. Crear 2 Usuarios
            Usuario usuario1 = new Usuario("10203040", "Ana María Gómez", "ana.gomez@email.com");
            Usuario usuario2 = new Usuario("50607080", "Carlos Pérez", "carlos.perez@email.com");

            Console.WriteLine("\n--- USUARIOS DE PRUEBA ---");
            Console.WriteLine(usuario1.ResumenCorto());
            Console.WriteLine(usuario1.DetalleCompleto());
            Console.WriteLine(usuario2.ResumenCorto());
            Console.WriteLine(usuario2.DetalleCompleto());

            // 3. Crear 1 Préstamo base
            Prestamo prestamo1 = new Prestamo(1, libro1, usuario1);
            Console.WriteLine("\n--- PRÉSTAMO INICIAL ---");
            Console.WriteLine(prestamo1.ResumenCorto());
            Console.WriteLine(prestamo1.DetalleCompleto());

            // Caso 1: Préstamo de 10 días con fecha límite mañana -> EstaVencido() debe ser false
            var prestamo10DiasLimiteManana = new Prestamo(
                idPrestamo: 10,
                libro: libro1,
                usuario: usuario1,
                fechaPrestamo: DateTime.Now.AddDays(-10),
                fechaLimite: DateTime.Now.AddDays(1)
            );

            // Caso 2: Préstamo con fecha límite ayer -> EstaVencido() debe ser true
            var prestamoLimiteAyer = new Prestamo(
                idPrestamo: 11,
                libro: libro2,
                usuario: usuario2,
                fechaPrestamo: DateTime.Now.AddDays(-8),
                fechaLimite: DateTime.Now.AddDays(-1)
            );

            Console.WriteLine("\n--- PRUEBAS DE VENCIMIENTO (FechaLimite) ---");
            Console.WriteLine("Préstamo 10 días (límite mañana):");
            Console.WriteLine(prestamo10DiasLimiteManana.DetalleCompleto());
            Console.WriteLine($"¿Está vencido? (Esperado: False) -> {prestamo10DiasLimiteManana.EstaVencido()}");

            Console.WriteLine("\nPréstamo con límite ayer:");
            Console.WriteLine(prestamoLimiteAyer.DetalleCompleto());
            Console.WriteLine($"¿Está vencido? (Esperado: True) -> {prestamoLimiteAyer.EstaVencido()}");
        }

        // --- MÉTODO CON LAS PRUEBAS OBLIGATORIAS DE LA EV08 ---
        static void EjecutarPruebasEV08()
        {
            Console.Clear();
            Console.WriteLine("============================================================");
            Console.WriteLine(" PRUEBAS DE SERVICIOS, LIST<T>, KPIs Y ARRAY VS LIST (EV08) ");
            Console.WriteLine("============================================================\n");

            // --- 1. COMPARACIÓN ARRAY VS LIST ---
            string[] librosArray = { "Cien años de soledad", "1984", "El túnel" };
            List<string> librosList = new List<string>(librosArray);

            Console.WriteLine("--- 1. COMPARACIÓN ARRAY VS LIST ---");
            Console.WriteLine($"Array inicial ({librosArray.Length} elementos, tamaño fijo): {string.Join(" | ", librosArray)}");
            Console.WriteLine($"List<T> inicial ({librosList.Count} elementos, tamaño dinámico): {string.Join(" | ", librosList)}");

            librosList.Add("Rayuela");
            librosList.Remove("1984");

            Console.WriteLine("Después de Add(\"Rayuela\") y Remove(\"1984\") en List<T>:");
            Console.WriteLine($"  Array (longitud fija {librosArray.Length}): {string.Join(" | ", librosArray)}");
            Console.WriteLine($"  List<T> (cantidad {librosList.Count}):   {string.Join(" | ", librosList)}");
            Console.WriteLine("Conclusión: Array mantiene su capacidad fija; List<T> crece y reduce elementos en tiempo de ejecución.\n");

            Console.WriteLine("--- 1. COMPARACIÓN ARRAY VS LIST ---");
            Console.WriteLine($"Array fijo (Length): {librosArray.Length} elementos.");
            Console.WriteLine($"List<T> dinámica (Count): {librosList.Count} elementos.");
            Console.WriteLine("Explicación: El Array tiene longitud fija definida al crearse; List<T> ajusta su tamaño dinámicamente y facilita búsquedas, ordenaciones y estadísticas.");

            // 8. Instanciar servicios y agregar datos de prueba
            _database.Initialize();
            var libroService = new LibroService(_libroRepository);
            var usuarioService = new UsuarioService(_usuarioRepository);
            var prestamoService = new PrestamoService(_prestamoRepository, _libroRepository, _usuarioRepository);


            Libro libro1 = new Libro("978-0143127741", "Cien años de soledad", "Gabriel García Márquez", 1967);
            Libro libro2 = new Libro("978-0451524935", "1984", "George Orwell", 1949);
            Libro libro3 = new Libro("978-0061120084", "Matar a un ruiseñor", "Harper Lee", 1960);

            libroService.AgregarLibro(libro1);
            libroService.AgregarLibro(libro2);
            libroService.AgregarLibro(libro3);

            Usuario usuario1 = new Usuario("10203040", "Ana María Gómez", "ana.gomez@email.com");
            Usuario usuario2 = new Usuario("50607080", "Carlos Pérez", "carlos.perez@email.com");

            usuarioService.AgregarUsuario(usuario1);
            usuarioService.AgregarUsuario(usuario2);

            Prestamo prestamo1 = new Prestamo(1, libro1, usuario1);
            Prestamo prestamo2 = new Prestamo(2, libro2, usuario2);

            prestamoService.AgregarPrestamo(prestamo1);
            prestamoService.AgregarPrestamo(prestamo2);
            Prestamo prestamo3 = new Prestamo(3, libro3, usuario1);
            prestamo3.FechaPrestamo = DateTime.Now.AddDays(-5);
            prestamo3.FechaDevolucion = DateTime.Now;
            prestamo3.Estado = EstadoPrestamo.Devuelto;
            libro3.Disponible = true;

            prestamoService.AgregarPrestamo(prestamo3);


            // Búsquedas
            Console.WriteLine("\n--- 2. BÚSQUEDAS ---");
            var encontradoIsbn = libroService.BuscarPorIsbn("978-0451524935");
            Console.WriteLine($"Buscar libro por ISBN: {(encontradoIsbn != null ? encontradoIsbn.ResumenCorto() : "No encontrado")}");

            var encontradoDoc = usuarioService.BuscarPorDocumento("10203040");
            Console.WriteLine($"Buscar usuario por documento: {(encontradoDoc != null ? encontradoDoc.ResumenCorto() : "No encontrado")}");

            var encontradoPrestamo = prestamoService.BuscarPorId(1);
            Console.WriteLine($"Buscar préstamo por ID 1: {(encontradoPrestamo != null ? encontradoPrestamo.ResumenCorto() : "No encontrado")}");

            // Ordenaciones
            Console.WriteLine("\n--- 3. ORDENACIONES ---");
            Console.WriteLine("Libros ordenados por título:");
            foreach (var l in libroService.OrdenarPorTitulo())
            {
                Console.WriteLine($" - {l.ResumenCorto()}");
            }

            Console.WriteLine("Usuarios ordenados por nombre:");
            foreach (var u in usuarioService.OrdenarPorNombre())
            {
                Console.WriteLine($" - {u.ResumenCorto()}");
            }

            Console.WriteLine("Préstamos ordenados por fecha límite:");
            foreach (var p in prestamoService.OrdenarPorFechaLimite())
            {
                Console.WriteLine($" - {p.ResumenCorto()}");
            }

            // Estadísticas (KPIs)
            Console.WriteLine("\n--- 4. ESTADÍSTICAS (KPIs) ---");
            Console.WriteLine($"Libros -> Total: {libroService.ObtenerTotalLibros()} | Disponibles: {libroService.ObtenerLibrosDisponibles()} | Prestados: {libroService.ObtenerLibrosPrestados()}");
            Console.WriteLine($"Usuarios -> Total: {usuarioService.ObtenerTotalUsuarios()} | Activos: {usuarioService.ObtenerUsuariosActivos()} | Inactivos: {usuarioService.ObtenerUsuariosInactivos()}");
            Console.WriteLine($"Préstamos -> Total: {prestamoService.ObtenerTotalPrestamos()} | Activos: {prestamoService.ObtenerPrestamosActivos()} | Vencidos: {prestamoService.ObtenerPrestamosVencidos()} | Devueltos: {prestamoService.ObtenerPrestamosDevueltos()}");
            Console.WriteLine($"Promedio días de préstamo: {prestamoService.ObtenerPromedioDiasPrestamo():F1} días");

            Console.WriteLine("\n==================================================");
        }
    }
}