using MediatR;
using FluentValidation;
using BootcampCLT.Application.Behaviors;
using BootcampCLT.Application.Commands;
using BootcampCLT.Application.Validation;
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

        services.AddTransient<IValidator<CreateProductCommand>, CreateProductValidator>();
        services.AddTransient<IValidator<UpdateProductCommand>, UpdateProductValidator>();
        services.AddTransient<IValidator<PatchProductCommand>, PatchProductValidator>();
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        return services;
    }
}
