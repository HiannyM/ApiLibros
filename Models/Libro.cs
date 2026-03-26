using System.Text.Json.Serialization;

namespace WebApi_Libros.Models
{
    public class Libro
    {
        public int Id { get; set; }
        [JsonPropertyName("titulo_obra")]
        public string Titulo { get; set; } = "";
        public string Autor { get; set; } = "";
        [JsonIgnore] // Requisito: Usar al menos un atributo JsonIgnore
        public string? NotasInternas { get; set; }

        [JsonIgnore]
        public int AñoPublicacion { get; set; }

        public bool Disponible { get; set; }
    }



}

