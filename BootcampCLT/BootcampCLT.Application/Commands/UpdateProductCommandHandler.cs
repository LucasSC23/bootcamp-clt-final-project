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
    private readonly IProductWriter _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStockPolicy _stockPolicy;

    public UpdateProductCommandHandler(
        IProductWriter repository,
        IUnitOfWork unitOfWork,
        IStockPolicy stockPolicy)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _stockPolicy = stockPolicy;
    }

    public async Task<ProductDto?> Handle(
        UpdateProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = await _repository.FindForUpdateAsync(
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

        await _unitOfWork.SaveChangesAsync(
            cancellationToken
        );

        return product.ToDto();
    }
}
