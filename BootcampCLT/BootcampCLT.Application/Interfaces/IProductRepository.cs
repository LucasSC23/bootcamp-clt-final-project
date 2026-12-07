
using BootcampCLT.Domain.Entities;

namespace BootcampCLT.Application.Interfaces;

// Define las operaciones de persistencia necesarias
// para los casos de uso de productos.
public interface IProductRepository
{
    // Obtiene todos los productos activos.
    Task<IReadOnlyList<Product>> GetAllAsync(
        CancellationToken cancellationToken);

    // Busca un producto activo por su ID.
    Task<Product?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken);

    // Agrega un producto al contexto de persistencia.
    Task AddAsync(
        Product product,
        CancellationToken cancellationToken);

    // Guarda los cambios pendientes en la base de datos.
    Task SaveChangesAsync(
        CancellationToken cancellationToken);
}