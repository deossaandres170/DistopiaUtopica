using System.Collections.Generic;
using system_books.Models;

namespace DistopiaUtopica.Repositories
{
    public interface ILibroRepository
    {
        long Crear(Libro libro);
        IReadOnlyList<Libro> ObtenerTodos();
        Libro? ObtenerPorId(long id);
        Libro? ObtenerPorIsbn(string isbn);
        bool Actualizar(Libro libro);
        bool Eliminar(long id);
        int ContarTotal();
        int ContarDisponibles();
    }
}
