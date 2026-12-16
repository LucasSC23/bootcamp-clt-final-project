using MediatR;
using BootcampCLT.Application.DTOs;
using BootcampCLT.Application.Interfaces;
using BootcampCLT.Application.Mappings;
using BootcampCLT.Application.Policies;
using BootcampCLT.Domain.Entities;

namespace BootcampCLT.Application.Commands;

// Ejecuta el caso de uso de creacion de productos.
public class CreateProductCommandHandler
    : IRequestHandler<CreateProductCommand, ProductDto>
{
    private readonly IProductRepository _repository;
    private readonly StockPolicy _stockPolicy;

    public CreateProductCommandHandler(
        IProductRepository repository,
        StockPolicy stockPolicy)
    {
        _repository = repository;
        _stockPolicy = stockPolicy;
    }

    public async Task<ProductDto> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        // Valida el stock minimo configurable.
        _stockPolicy.Validate(request.Stock);

        // Crea el producto aplicando las reglas del dominio.
        var product = new Product(
            request.Name,
            request.Description,
            request.Price,
            request.Stock
        );

        await _repository.AddAsync(
            product,
            cancellationToken
        );

        await _repository.SaveChangesAsync(
            cancellationToken
        );

        return product.ToDto();
    }
}