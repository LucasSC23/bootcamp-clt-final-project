using MediatR;
using BootcampCLT.Application.DTOs;
using BootcampCLT.Application.Interfaces;
using BootcampCLT.Application.Mappings;
using BootcampCLT.Application.Policies;

namespace BootcampCLT.Application.Commands;

// Ejecuta el caso de uso de actualizacion de productos.
public class UpdateProductCommandHandler
    : IRequestHandler<UpdateProductCommand, ProductDto?>
{
    private readonly IProductRepository _repository;
    private readonly StockPolicy _stockPolicy;

    public UpdateProductCommandHandler(
        IProductRepository repository,
        StockPolicy stockPolicy)
    {
        _repository = repository;
        _stockPolicy = stockPolicy;
    }

    public async Task<ProductDto?> Handle(
        UpdateProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(
            request.Id,
            cancellationToken
        );

        if (product is null || !product.IsActive)
        {
            return null;
        }

        // Valida el stock minimo configurable.
        _stockPolicy.Validate(request.Stock);

        product.Update(
            request.Name,
            request.Description,
            request.Price,
            request.Stock
        );

        await _repository.SaveChangesAsync(
            cancellationToken
        );

        return product.ToDto();
    }
}