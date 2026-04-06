using System.ComponentModel.DataAnnotations;

namespace BiblioSmart.Models
{
    public class Libro
    {
        public int Id { get; set; }

        public string Titulo { get; set; }

        public string Autor { get; set; }

        public int Stock { get; set; }
    }
}