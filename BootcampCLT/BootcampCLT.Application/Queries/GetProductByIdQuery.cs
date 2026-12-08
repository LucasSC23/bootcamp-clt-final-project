using MediatR;
using BootcampCLT.Application.DTOs;

namespace BootcampCLT.Application.Queries;

// Representa la solicitud para consultar un producto por su ID.
public record GetProductByIdQuery(Guid Id)
    : IRequest<ProductDto?>;