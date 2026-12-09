using BootcampCLT.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BootcampCLT.Infrastructure.Configurations;

// Configura el almacenamiento de la entidad Product.
public class ProductConfiguration
    : IEntityTypeConfiguration<Product>
{
    public void Configure(
        EntityTypeBuilder<Product> builder)
    {
        // Define el nombre de la tabla.
        builder.ToTable("Products");

        // Establece la clave primaria.
        builder.HasKey(product => product.Id);

        // Configura las propiedades obligatorias.
        builder.Property(product => product.Name)
            .IsRequired();

        builder.Property(product => product.Description)
            .IsRequired();

        // Configura la precisión del precio.
        builder.Property(product => product.Price)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(product => product.Stock)
            .IsRequired();

        builder.Property(product => product.IsActive)
            .IsRequired();

        // Configura las fechas.
        builder.Property(product => product.CreatedAt)
            .IsRequired();

        builder.Property(product => product.UpdatedAt)
            .IsRequired(false);
    }
}