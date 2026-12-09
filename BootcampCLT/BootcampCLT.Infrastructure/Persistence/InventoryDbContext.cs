using BootcampCLT.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BootcampCLT.Infrastructure.Persistence;

// Representa el contexto de nuestra base de datos.
public class InventoryDbContext : DbContext
{
    // Recibe las opciones de configuración.
    public InventoryDbContext(
        DbContextOptions<InventoryDbContext> options)
        : base(options)
    {
    }

    // Representa la colección de productos.
    public DbSet<Product> Products => Set<Product>();

    // Configura el modelo de la base de datos.
    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplica las configuraciones de las entidades.
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(InventoryDbContext).Assembly
        );
    }
}