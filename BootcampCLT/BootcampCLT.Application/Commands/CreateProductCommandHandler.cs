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
    private readonly IProductWriter _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStockPolicy _stockPolicy;

    public CreateProductCommandHandler(
        IProductWriter repository,
        IUnitOfWork unitOfWork,
        IStockPolicy stockPolicy)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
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

        await _unitOfWork.SaveChangesAsync(
            cancellationToken
        );

        return product.ToDto();
    }
}
