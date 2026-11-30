using System;

namespace system_books.Models
{
    public class Prestamo
    {
        public int IdPrestamo { get; set; }
        public Libro LibroPrestado { get; set; }
        public Usuario UsuarioPrestatario { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaLimite { get; set; }
        public DateTime? FechaDevolucion { get; set; }
        public EstadoPrestamo Estado { get; set; }

        public Prestamo()
        {
            FechaPrestamo = DateTime.Now;
            FechaLimite = FechaPrestamo.AddDays(7);
            FechaDevolucion = null;
            Estado = EstadoPrestamo.Activo;
        }

        // Constructor conservado para compatibilidad con llamadas anteriores (límite por defecto a 7 días)
        public Prestamo(int idPrestamo, Libro libro, Usuario usuario)
            : this(idPrestamo, libro, usuario, DateTime.Now, DateTime.Now.AddDays(7))
        {
        }

        // Constructor completo recibiendo FechaLimite (y opcionalmente fechaPrestamo y fechaDevolucion)
        public Prestamo(
            int idPrestamo,
            Libro libro,
            Usuario usuario,
            DateTime fechaPrestamo,
            DateTime fechaLimite,
            DateTime? fechaDevolucion = null,
            EstadoPrestamo estado = EstadoPrestamo.Activo)
        {
            IdPrestamo = idPrestamo;
            LibroPrestado = libro;
            UsuarioPrestatario = usuario;
            FechaPrestamo = fechaPrestamo;
            FechaLimite = fechaLimite;
            FechaDevolucion = fechaDevolucion;
            Estado = estado;

            if (libro != null && estado == EstadoPrestamo.Activo && !fechaDevolucion.HasValue)
            {
                libro.Disponible = false;
            }
        }

        public bool EstaVencido()
        {
            if (Estado == EstadoPrestamo.Devuelto)
            {
                return false;
            }

            DateTime fechaVencimiento = FechaLimite != default
            ? FechaLimite
            : FechaPrestamo.AddDays(7);

            return DateTime.Now > fechaVencimiento;
        }

        public int DiasTranscurridos()
        {
            DateTime fechaFin = FechaDevolucion ?? DateTime.Now;
            TimeSpan diferencia = fechaFin - FechaPrestamo;
            return diferencia.Days;
        }

        public string ResumenCorto()
        {
            return $"Préstamo #{IdPrestamo} - Libro: {LibroPrestado?.Titulo} | Usuario: {UsuarioPrestatario?.Nombre} | Estado: {Estado}";
        }

        public string DetalleCompleto()
        {
            string fechaDevStr = FechaDevolucion.HasValue ? FechaDevolucion.Value.ToString("dd/MM/yyyy HH:mm") : "No devuelto aún";
            return $"Préstamo ID: {IdPrestamo}\n" +
                   $"  - {LibroPrestado?.DetalleCompleto()}\n" +
                   $"  - {UsuarioPrestatario?.DetalleCompleto()}\n" +
                   $"  - Fecha Préstamo: {FechaPrestamo:dd/MM/yyyy HH:mm}\n" +
                   $"  - Fecha Límite: {FechaLimite:dd/MM/yyyy HH:mm}\n" +
                   $"  - Fecha Devolución: {fechaDevStr}\n" +
                   $"  - Estado: {Estado}\n" +
                   $"  - ¿Está vencido?: {(EstaVencido() ? "Sí" : "No")}\n" +
                   $"  - Días transcurridos: {DiasTranscurridos()}";
        }

        public override string ToString()
        {
            return ResumenCorto();
        }
    }
}