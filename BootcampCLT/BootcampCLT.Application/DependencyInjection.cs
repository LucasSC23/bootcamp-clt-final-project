using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace BootcampCLT.Application;

// Centraliza las dependencias de Application.
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        // Registra automáticamente los Handlers.
        services.AddMediatR(configuration =>
            configuration.RegisterServicesFromAssembly(
                typeof(DependencyInjection).Assembly
            ));

        return services;
    }
}