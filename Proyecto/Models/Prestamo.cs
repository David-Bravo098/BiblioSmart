using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BiblioSmart.Models
{
    public class Prestamo
    {
        public int Id { get; set; }

        [Display(Name = "Libro")]
        public int LibroId { get; set; }

        [ForeignKey("LibroId")]
        public Libro? Libro { get; set; }

        // OPCIONAL
        [Display(Name = "Estudiante")]
        public int? EstudianteId { get; set; }

        [ForeignKey("EstudianteId")]
        public Estudiante? Estudiante { get; set; }

        [Display(Name = "Fecha de préstamo")]
        public DateTime FechaPrestamo { get; set; }

        [Display(Name = "Fecha de devolución")]
        public DateTime? FechaDevolucion { get; set; }

        // USUARIO QUE HIZO EL PRÉSTAMO
        public string? UsuarioNombre { get; set; }
    }
}