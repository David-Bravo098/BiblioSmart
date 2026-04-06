using BiblioSmart.Models;
using System;

namespace Proyecto.Models   // 👈 usa el mismo namespace que todo tu proyecto
{
    public class Prestamo
    {
        public int Id { get; set; }

        public int LibroId { get; set; }
        public Libro Libro { get; set; } // ✅ CORREGIDO

        public int EstudianteId { get; set; }
        public Estudiante Estudiante { get; set; }

        public DateTime FechaPrestamo { get; set; }
        public DateTime? FechaDevolucion { get; set; }
    }
}