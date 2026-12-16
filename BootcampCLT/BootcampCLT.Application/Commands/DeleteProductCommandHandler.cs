using MediatR;
using BootcampCLT.Application.Interfaces;

namespace BootcampCLT.Application.Commands;

// Ejecuta la eliminación lógica de un producto.
public class DeleteProductCommandHandler
    : IRequestHandler<DeleteProductCommand, bool>
{
    private readonly IProductWriter _repository;
    private readonly IUnitOfWork _unitOfWork;

    // Recibe el repositorio mediante inyección de dependencias.
    public DeleteProductCommandHandler(
        IProductWriter repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    // Procesa la solicitud de eliminación.
    public async Task<bool> Handle(
        DeleteProductCommand request,
        CancellationToken cancellationToken)
    {
        // Busca el producto solicitado.
        var product = await _repository.FindForUpdateAsync(
            request.Id,
            cancellationToken
        );

        // Verifica que exista y esté activo.
        if (product is null || !product.IsActive)
        {
            return false;
        }

        // Desactiva el producto sin eliminarlo físicamente.
        product.Deactivate();

        // Persiste los cambios.
        await _unitOfWork.SaveChangesAsync(
            cancellationToken
        );

        return true;
    }
}
