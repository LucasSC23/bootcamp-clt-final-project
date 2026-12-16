using BootcampCLT.Domain.Entities;

namespace BootcampCLT.Application.Interfaces;

// Los comandos trabajan con entidades rastreadas por la persistencia.
public interface IProductWriter
{
    Task<Product?> FindForUpdateAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(Product product, CancellationToken cancellationToken);
}
