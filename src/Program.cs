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
        static void RegistrarLibro()
        {
            Console.WriteLine("Has seleccionado: Registrar Libro");
        }
        static void ListarTodos()
        {
            Console.WriteLine("Has seleccionado: Listar todos");
        }
        static void ListarDisponibles()
        {
            Console.WriteLine("Has seleccionado: Listar disponibles");
        }
        static void ListarLibrosPrestados()
        {
            Console.WriteLine("Has seleccionado: Listar prestamos");
        }
        static void VerDetallePorID()
        {
            Console.WriteLine("Has seleccionado: Ver detalle (por ID/ISBN)");
        }
        static void EditarTitulo()
        {
            Console.WriteLine("Has seleccionado: Editar Título");
        }
        static void EditarAutor()
        {
            Console.WriteLine("Has seleccionado: Editar Autor");
        }
        static void EditarAño()
        {
            Console.WriteLine("Has seleccionado: Editar Año / Categoría");
        }
        static void EliminarLibro()
        {
            Console.WriteLine("Has seleccionado: Eliminar libro");
        }
        static void RegistrarUsuario()
        {
            Console.WriteLine("Has seleccionado: Registrar Usuario");
        }
        static void ListarUsuarios()
        {
            Console.WriteLine("Has seleccionado: Listar Usuarios");
        }
        static void VerdDetalleUsuarioPorID()
        {
            Console.WriteLine("Has seleccionado: Ver detalle de usuario (por ID/ documento) ");
        }
        static void EditarNombre()
        {
            Console.WriteLine("Has seleccionado: Editar nombre ");
        }
        static void EditarContacto()
        {
            Console.WriteLine("Has seleccionado: Editar contacto ");
        }
        static void ActivarDesactivar()
        {
            Console.WriteLine("Has seleccionado: Activar/Desacticar ");
        }
        static void EliminarUsuario()
        {
            Console.WriteLine("Has seleccionado: Eliminar usuario ");
        }
        static void CrearPrestamo()
        {
            Console.WriteLine("Has seleccionado: Crear prestamo ");
        }
        static void PrestamosListarTodos()
        {
            Console.WriteLine("Has seleccionado: Listar todos los prestamos ");
        }
        static void PrestamosListarActivos()
        {
            Console.WriteLine("Has seleccionado: Listar los prestamos activos ");
        }
        static void PreestamosListarCerrados()
        {
            Console.WriteLine("Has seleccionado: Listar los prestamos cerrados o (devueltos)");
        }
        static void RegistrarDevolucion()
        {
            Console.WriteLine("Has seleccionado: Registrar devolución ");
        }
        static void ElliminarPrestamo()
        {
            Console.WriteLine("Has seleccionado: Eliminar prestamos ");
        }
        static void VerDetallePrestamoPorID()
        {
            Console.WriteLine("Has seleccionado: Ver detalle de prestamo por (ID) ");
        }
        static void BuscarLibro()
        {
            Console.WriteLine("\n--- BUSCAR LIBRO POR ISBN ---");
            Console.Write("Ingrese el ISBN: ");
            string isbn = (Console.ReadLine() ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(isbn))
            {
                Console.WriteLine("Debe ingresar un ISBN válido.");
                return;
            }

            var libro = _libroService.BuscarPorIsbn(isbn);
            if (libro != null)
            {
                Console.WriteLine("Libro encontrado:");
                Console.WriteLine(libro.DetalleCompleto());
            }
            else
            {
                Console.WriteLine($"No se encontró ningún libro con ISBN '{isbn}'.");
            }
        }
        static void BuscarUsuario()
        {
            Console.WriteLine("\n--- BUSCAR USUARIO POR DOCUMENTO ---");
            Console.Write("Ingrese el número de documento: ");
            string documento = (Console.ReadLine() ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(documento))
            {
                Console.WriteLine("Debe ingresar un documento válido.");
                return;
            }

            var usuario = _usuarioService.BuscarPorDocumento(documento);
            if (usuario != null)
            {
                Console.WriteLine("Usuario encontrado:");
                Console.WriteLine(usuario.DetalleCompleto());
            }
            else
            {
                Console.WriteLine($"No se encontró ningún usuario con documento '{documento}'.");
            }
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
            Console.WriteLine("Has seleccionado: Guardar datos");
        }
        static void CargarDatos()
        {
            Console.WriteLine("Has seleccionado: Cargar datos");
        }
        static void ReiniciarDatos()
        {
            Console.WriteLine("Has seleccionado: Reiniciar datos ");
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