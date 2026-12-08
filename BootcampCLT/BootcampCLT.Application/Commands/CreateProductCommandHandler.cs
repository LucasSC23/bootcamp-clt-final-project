using MediatR;
using BootcampCLT.Application.DTOs;
using BootcampCLT.Application.Interfaces;
using BootcampCLT.Application.Mappings;
using BootcampCLT.Domain.Entities;

namespace BootcampCLT.Application.Commands;

// Ejecuta el caso de uso de creación de productos.
public class CreateProductCommandHandler
    : IRequestHandler<CreateProductCommand, ProductDto>
{
    private readonly IProductRepository _repository;

    // Recibe el repositorio mediante inyección de dependencias.
    public CreateProductCommandHandler(
        IProductRepository repository)
    {
        _repository = repository;
    }

    // Procesa la solicitud de creación.
    public async Task<ProductDto> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        // Crea el producto aplicando las reglas del dominio.
        var product = new Product(
            request.Name,
            request.Description,
            request.Price,
            request.Stock
        );

        // Agrega el producto al repositorio.
        await _repository.AddAsync(
            product,
            cancellationToken
        );

        // Guarda los cambios.
        await _repository.SaveChangesAsync(
            cancellationToken
        );

        // Convierte la entidad en un DTO.
        return product.ToDto();
    }
}