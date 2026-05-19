using System.Collections.Generic;

namespace BiblioSmart.Models   // 👈 DEBE ser igual en TODO el proyecto
{
    public class Estudiante
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Documento { get; set; }

        public List<Prestamo> Prestamos { get; set; }
    }
}