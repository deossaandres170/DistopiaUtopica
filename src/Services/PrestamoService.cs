using System;
using System.Collections.Generic;
using System.Linq;
using system_books.Models;

namespace DistopiaUtopica.Services
{
    public class PrestamoService
    {
        private List<Prestamo> prestamos = new List<Prestamo>();

        // Criterio común para determinar si un préstamo no devuelto está vencido
        private static bool EsPrestamoVencido(Prestamo p)
        {
            if (p.Estado == EstadoPrestamo.Devuelto)
            {
                return false;
            }

            if (p.Estado == EstadoPrestamo.Vencido)
            {
                return true;
            }

            DateTime fechaLimiteEfectiva = p.FechaLimite != default
                ? p.FechaLimite
                : p.FechaPrestamo.AddDays(7);

            return DateTime.Now > fechaLimiteEfectiva || (DateTime.Now - p.FechaPrestamo).TotalDays > 7;
        }

        private static bool EsPrestamoActivoVigente(Prestamo p)
        {
            return p.Estado != EstadoPrestamo.Devuelto && !EsPrestamoVencido(p);
        }

        public int ObtenerTotalPrestamos() => prestamos.Count;

        public int ObtenerPrestamosActivos() => prestamos.Count(EsPrestamoActivoVigente);

        public int ObtenerPrestamosVencidos() => prestamos.Count(EsPrestamoVencido);

        public int ObtenerPrestamosDevueltos() => prestamos.Count(p => p.Estado == EstadoPrestamo.Devuelto);

        public double ObtenerPromedioDiasPrestamo()
        {
            var devueltos = prestamos.Where(p => p.FechaDevolucion.HasValue).ToList();
            if (!devueltos.Any()) return 0;

            return devueltos.Average(p => (p.FechaDevolucion!.Value - p.FechaPrestamo).TotalDays);
        }

        // 3. Operaciones básicas
        public void AgregarPrestamo(Prestamo prestamo)
        {
            prestamos.Add(prestamo);
        }

        public bool EliminarPrestamo(int id)
        {
            var prestamo = BuscarPorId(id);
            if (prestamo != null)
            {
                return prestamos.Remove(prestamo);
            }
            return false;
        }

        public List<Prestamo> ObtenerTodos()
        {
            return prestamos;
        }

        // 4. Búsquedas (por ID o estado)
        public Prestamo? BuscarPorId(int id)
        {
            return prestamos.FirstOrDefault(p => p.IdPrestamo == id);
        }

        public List<Prestamo> BuscarPorEstado(EstadoPrestamo estado)
        {
            return estado switch
            {
                EstadoPrestamo.Devuelto => prestamos.Where(p => p.Estado == EstadoPrestamo.Devuelto).ToList(),
                EstadoPrestamo.Vencido => prestamos.Where(EsPrestamoVencido).ToList(),
                EstadoPrestamo.Activo => prestamos.Where(EsPrestamoActivoVigente).ToList(),
                _ => prestamos.Where(p => p.Estado == estado).ToList()
            };
        }

        // 5. Ordenación (por fecha límite)
        public List<Prestamo> OrdenarPorFechaLimite()
        {
            return prestamos
                .OrderBy(p => p.FechaLimite != default ? p.FechaLimite : p.FechaPrestamo.AddDays(7))
                .ToList();
        }
    }
}