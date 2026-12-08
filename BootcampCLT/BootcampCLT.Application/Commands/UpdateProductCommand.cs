using MediatR;
using BootcampCLT.Application.DTOs;

namespace BootcampCLT.Application.Commands;

// Contiene los datos necesarios para actualizar un producto.
public record UpdateProductCommand(
    Guid Id,
    string Name,
    string? Description,
    decimal Price,
    int Stock
) : IRequest<ProductDto?>;