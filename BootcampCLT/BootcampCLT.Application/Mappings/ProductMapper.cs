
using BootcampCLT.Application.DTOs;
using BootcampCLT.Domain.Entities;

namespace BootcampCLT.Application.Mappings;

// Centraliza la conversión de entidades a DTOs.
public static class ProductMapper
{
    // Transforma un Product en un ProductDto.
    public static ProductDto ToDto(this Product product)
    {
        return new ProductDto(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.Stock,
            product.IsActive,
            product.CreatedAt,
            product.UpdatedAt
        );
    }
}