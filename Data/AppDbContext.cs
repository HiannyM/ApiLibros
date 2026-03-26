using Microsoft.EntityFrameworkCore;
using WebApi_Libros.Models;

namespace WebApi_Libros.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Libro> Libros => Set<Libro>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Libro>().HasData(
            new Libro { Id = 1, Titulo = "Clean Code", Autor = "Robert Martin", AñoPublicacion = 2008, Disponible = true },
            new Libro { Id = 2, Titulo = "Refactoring", Autor = "Martin Fowler", AñoPublicacion = 1999, Disponible = true },
            new Libro { Id = 3, Titulo = "Design Patterns", Autor = "GoF", AñoPublicacion = 1994, Disponible = false }
        );
    }
}