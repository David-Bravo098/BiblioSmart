using BiblioSmart.Models;
using Microsoft.EntityFrameworkCore;

namespace BiblioSmart.Data
{
    public class BiblioContext : DbContext
    {
        public BiblioContext(DbContextOptions<BiblioContext> options)
            : base(options)
        {
        }

        public DbSet<Libro> Libros { get; set; }

        public DbSet<Estudiante> Estudiantes { get; set; }

        public DbSet<Prestamo> Prestamos { get; set; }

        public DbSet<Categoria> Categorias { get; set; }

        public DbSet<Usuario> Usuarios { get; set; }

       
    }
}