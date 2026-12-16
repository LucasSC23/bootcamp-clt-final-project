using BootcampCLT.Application.DTOs;
using BootcampCLT.Application.Interfaces;
using BootcampCLT.Application.Mappings;
using BootcampCLT.Application.Policies;
using MediatR;

namespace BootcampCLT.Application.Commands;

public sealed class PatchProductCommandHandler(IProductWriter repository, IUnitOfWork unitOfWork, IStockPolicy stockPolicy)
    : IRequestHandler<PatchProductCommand, ProductDto?>
{
    public async Task<ProductDto?> Handle(PatchProductCommand request, CancellationToken cancellationToken)
    {
        var product = await repository.FindForUpdateAsync(request.Id, cancellationToken);
        if (product is null || !product.IsActive) return null;

        // Un cambio de política no bloquea cambios de otros campos de productos antiguos.
        if (request.Stock is int stock) stockPolicy.Validate(stock);

        product.Update(request.Name ?? product.Name, request.Description ?? product.Description,
            request.Price ?? product.Price, request.Stock ?? product.Stock);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return product.ToDto();
    }
}
