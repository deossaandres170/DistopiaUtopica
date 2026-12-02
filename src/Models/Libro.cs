using System;

namespace system_books.Models
{
    public class Libro
    {
        public int Id { get; set; }
        public string Isbn { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;
        public int AnioPublicacion { get; set; }
        public string Categoria { get; set; } = "General";
        public bool Disponible { get; set; }

        public Libro()
        {
            Disponible = true;
            Categoria = "General";
        }

        public Libro(string isbn, string titulo, string autor, int anioPublicacion)
            : this(isbn, titulo, autor, anioPublicacion, "General")
        {
        }

        public Libro(string isbn, string titulo, string autor, int anioPublicacion, string categoria)
        {
            Isbn = isbn;
            Titulo = titulo;
            Autor = autor;
            AnioPublicacion = anioPublicacion;
            Categoria = string.IsNullOrWhiteSpace(categoria) ? "General" : categoria;
            Disponible = true;
        }

        public string ResumenCorto()
        {
            return $"[{Isbn}] '{Titulo}' por {Autor}";
        }

        public string DetalleCompleto()
        {
            string estadoDisp = Disponible ? "Disponible" : "Prestado";
            return $"Libro -> ISBN: {Isbn} | Título: {Titulo} | Autor: {Autor} | Categoría: {Categoria} | Año: {AnioPublicacion} | Estado: {estadoDisp}";
        }

        public override string ToString()
        {
            return ResumenCorto();
        }
    }
}