using MediatR;
using BootcampCLT.Application.DTOs;
using BootcampCLT.Application.Interfaces;
using BootcampCLT.Application.Mappings;

namespace BootcampCLT.Application.Commands;

// Ejecuta el caso de uso de actualización de productos.
public class UpdateProductCommandHandler
    : IRequestHandler<UpdateProductCommand, ProductDto?>
{
    private readonly IProductRepository _repository;

    // Recibe el repositorio mediante inyección de dependencias.
    public UpdateProductCommandHandler(
        IProductRepository repository)
    {
        _repository = repository;
    }

    // Procesa la solicitud de actualización.
    public async Task<ProductDto?> Handle(
        UpdateProductCommand request,
        CancellationToken cancellationToken)
    {
        // Busca el producto por su identificador.
        var product = await _repository.GetByIdAsync(
            request.Id,
            cancellationToken
        );

        // Verifica que el producto exista y esté activo.
        if (product is null || !product.IsActive)
        {
            return null;
        }

        // Actualiza el producto aplicando las reglas del dominio.
        product.Update(
            request.Name,
            request.Description,
            request.Price,
            request.Stock
        );

        // Persiste los cambios realizados.
        await _repository.SaveChangesAsync(
            cancellationToken
        );

        // Devuelve el producto actualizado.
        return product.ToDto();
    }
}