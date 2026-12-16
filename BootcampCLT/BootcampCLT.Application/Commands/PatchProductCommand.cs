using BootcampCLT.Application.DTOs;
using MediatR;

namespace BootcampCLT.Application.Commands;

// Null significa que el cliente no desea modificar ese campo.
public record PatchProductCommand(Guid Id, string? Name, string? Description, decimal? Price, int? Stock)
    : IRequest<ProductDto?>;
