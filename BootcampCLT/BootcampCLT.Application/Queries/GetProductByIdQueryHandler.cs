using MediatR;
using BootcampCLT.Application.DTOs;
using BootcampCLT.Application.Interfaces;
using BootcampCLT.Application.Mappings;

namespace BootcampCLT.Application.Queries;

// Ejecuta la búsqueda de un producto por su identificador.
public class GetProductByIdQueryHandler
    : IRequestHandler<GetProductByIdQuery, ProductDto?>
{
    private readonly IProductRepository _repository;

    // Recibe el repositorio mediante inyección de dependencias.
    public GetProductByIdQueryHandler(
        IProductRepository repository)
    {
        _repository = repository;
    }

    // Busca el producto solicitado.
    public async Task<ProductDto?> Handle(
        GetProductByIdQuery request,
        CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(
            request.Id,
            cancellationToken
        );

        // Si el producto no existe, devuelve null.
        if (product is null)
        {
            return null;
        }

        // Convierte la entidad encontrada en un DTO.
        return product.ToDto();
    }
}