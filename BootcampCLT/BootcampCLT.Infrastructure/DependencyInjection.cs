using BootcampCLT.Application.Interfaces;
using BootcampCLT.Infrastructure.Persistence;
using BootcampCLT.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BootcampCLT.Infrastructure;

// Centraliza las dependencias de infraestructura.
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Obtiene la cadena de conexión.
        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "DefaultConnection is not configured."
            );

        // Registra el contexto de PostgreSQL.
        services.AddDbContext<InventoryDbContext>(options =>
            options.UseNpgsql(connectionString));

        // Registra la implementación del repositorio.
        services.AddScoped<IProductRepository, ProductRepository>();

        return services;
    }
}