using MediatR;
using BootcampCLT.Application.DTOs;
using BootcampCLT.Application.Interfaces;
using BootcampCLT.Application.Mappings;

namespace BootcampCLT.Application.Queries;

// Ejecuta la consulta de todos los productos activos.
public class GetProductsQueryHandler
    : IRequestHandler<GetProductsQuery, IReadOnlyList<ProductDto>>
{
    private readonly IProductReader _repository;

    // Recibe el repositorio mediante inyección de dependencias.
    public GetProductsQueryHandler(IProductReader repository)
    {
        _repository = repository;
    }

    // Obtiene los productos y los convierte en DTOs.
    public async Task<IReadOnlyList<ProductDto>> Handle(
        GetProductsQuery request,
        CancellationToken cancellationToken)
    {
        var products = await _repository.GetAllAsync(
            request.Search, cancellationToken
        );

        return products
            .Select(product => product.ToDto())
            .ToList();
    }
}
