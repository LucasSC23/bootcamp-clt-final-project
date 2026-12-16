using BootcampCLT.Domain.Entities;

namespace BootcampCLT.Application.Interfaces;

// Las consultas nunca necesitan modificar entidades.
public interface IProductReader
{
    Task<IReadOnlyList<Product>> GetAllAsync(string? search, CancellationToken cancellationToken);
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
