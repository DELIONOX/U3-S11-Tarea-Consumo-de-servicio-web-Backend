using LibreriaBackend.Models;

namespace LibreriaBackend.Services
{
    public class LibroService
    {
        private readonly List<Libro> _libros = new()
        {
            new Libro { Id = 1, Titulo = "El Principito", Autor = "Antoine de Saint-Exupéry", Disponible = true },
            new Libro { Id = 2, Titulo = "Cien Años de Soledad", Autor = "Gabriel García Márquez", Disponible = false },
            new Libro { Id = 3, Titulo = "1984", Autor = "George Orwell", Disponible = true }
        };

        public List<Libro> ObtenerLibros()
        {
            return _libros;
        }

    }
}