using System.ComponentModel.DataAnnotations;

namespace BiblioSmart.Models
{
    public class Libro
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "El autor es obligatorio")]
        public string Autor { get; set; }

        [Required(ErrorMessage = "El stock es obligatorio")]
        public int Stock { get; set; }

        // CATEGORÍA
        public int CategoriaId { get; set; }

        public Categoria? Categoria { get; set; }

        // IMAGEN
        public string? ImagenUrl { get; set; }
    }
}