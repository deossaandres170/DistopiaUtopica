using System;
using System.Collections.Generic;
using system_books.Models;

namespace DistopiaUtopica.Repositories
{
    public interface IPrestamoRepository
    {
        long Crear(Prestamo prestamo);
        IReadOnlyList<Prestamo> ObtenerTodos();
        Prestamo? ObtenerPorId(long id);
        bool Actualizar(Prestamo prestamo);
        bool Eliminar(long id);
        int ContarTotal();
        int ContarActivos();
        long RegistrarPrestamoTransaccional(Prestamo prestamo);
        bool DevolverPrestamoTransaccional(long prestamoId, DateTime fechaDevolucion);
    }
}
