using MediatR;
using BootcampCLT.Application.DTOs;

namespace BootcampCLT.Application.Commands;

// Datos necesarios para registrar un producto.
public record CreateProductCommand(
    string Name,
    string? Description,
    decimal Price,
    int Stock
) : IRequest<ProductDto>;