
namespace BootcampCLT.Application.DTOs;

// Define la información de producto que recibe el cliente.
public record ProductDto(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    int Stock,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);