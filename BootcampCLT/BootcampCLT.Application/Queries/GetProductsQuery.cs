using MediatR;
using BootcampCLT.Application.DTOs;

namespace BootcampCLT.Application.Queries;

// Representa la solicitud para consultar todos los productos activos.
public record GetProductsQuery(string? Search = null)
    : IRequest<IReadOnlyList<ProductDto>>;
