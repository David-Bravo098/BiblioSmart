using BiblioSmart.Models;
using Microsoft.EntityFrameworkCore;
using Proyecto.Models;

namespace BiblioSmart.Data
{
    public class BiblioContext : DbContext
    {
        public BiblioContext(DbContextOptions<BiblioContext> options)
            : base(options)
        {
        }

        public DbSet<Libro> Libros { get; set; }
        public DbSet<Estudiante> Estudiantes { get; set; } // 👈 IMPORTANTE
        public DbSet<Prestamo> Prestamos { get; set; } // 👈 IMPORTANTE
    }
}