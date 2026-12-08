using MediatR;

namespace BootcampCLT.Application.Commands;

// Representa la solicitud para desactivar un producto.
public record DeleteProductCommand(Guid Id)
    : IRequest<bool>;