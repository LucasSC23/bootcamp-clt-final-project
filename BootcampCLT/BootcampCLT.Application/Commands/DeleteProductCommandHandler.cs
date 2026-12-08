using MediatR;
using BootcampCLT.Application.Interfaces;

namespace BootcampCLT.Application.Commands;

// Ejecuta la eliminación lógica de un producto.
public class DeleteProductCommandHandler
    : IRequestHandler<DeleteProductCommand, bool>
{
    private readonly IProductRepository _repository;

    // Recibe el repositorio mediante inyección de dependencias.
    public DeleteProductCommandHandler(
        IProductRepository repository)
    {
        _repository = repository;
    }

    // Procesa la solicitud de eliminación.
    public async Task<bool> Handle(
        DeleteProductCommand request,
        CancellationToken cancellationToken)
    {
        // Busca el producto solicitado.
        var product = await _repository.GetByIdAsync(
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
        await _repository.SaveChangesAsync(
            cancellationToken
        );

        return true;
    }
}