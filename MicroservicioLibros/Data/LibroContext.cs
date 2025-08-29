using Microsoft.EntityFrameworkCore;
using MicroservicioLibros.Models;

namespace MicroservicioLibros.Data
{
    public class LibroContext : DbContext
    {
        public LibroContext(DbContextOptions<LibroContext> options) : base(options) { }

        public DbSet<Libro> Libros { get; set; }
    }
}

