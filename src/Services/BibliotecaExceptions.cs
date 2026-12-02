using System;

namespace DistopiaUtopica.Services
{
    public class DatosInvalidosException : Exception
    {
        public DatosInvalidosException(string message) : base(message) { }
    }

    public class EntidadNoEncontradaException : Exception
    {
        public EntidadNoEncontradaException(string message) : base(message) { }
    }

    public class LibroNoDisponibleException : Exception
    {
        public LibroNoDisponibleException(string message) : base(message) { }
    }

    public class UsuarioInactivoException : Exception
    {
        public UsuarioInactivoException(string message) : base(message) { }
    }
}
