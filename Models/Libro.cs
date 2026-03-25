namespace WebApi_Libros.Models
{
    public class Libro
    {
            public int Id { get; set; }
            public string Titulo  { get; set; } = "";
            public string Autor { get; set; }
            public int AñoPublicacion { get; set; }
            public bool Disponible { get; set; }
        }

        // DTO para crear/actualizar (no exponemos el Id)
        public class LibroDto
        {
        public string Titulo { get; set; } = "";
        public string Autor { get; set; }
        public int AñoPublicacion { get; set; }
        public bool Disponible { get; set; }
    }
    }

