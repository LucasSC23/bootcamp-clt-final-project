using BootcampCLT.Application.Interfaces;
using BootcampCLT.Domain.Entities;
using BootcampCLT.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BootcampCLT.Infrastructure.Repositories;

public sealed class ProductRepository(InventoryDbContext context) : IProductReader, IProductWriter
{
    public async Task<IReadOnlyList<Product>> GetAllAsync(string? search, CancellationToken cancellationToken)
    {
        var query = context.Products.AsNoTracking().Where(p => p.IsActive);
        if (!string.IsNullOrWhiteSpace(search))
        {
            // Escapa comodines de LIKE: la búsqueda es por texto literal.
            var term = search.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
            query = query.Where(p => EF.Functions.ILike(p.Name, "%" + term + "%", "\\"));
        }
        return await query.OrderBy(p => p.Name).ThenBy(p => p.Id).ToListAsync(cancellationToken);
    }

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id && p.IsActive, cancellationToken);

    public Task<Product?> FindForUpdateAsync(Guid id, CancellationToken cancellationToken) =>
        context.Products.FirstOrDefaultAsync(p => p.Id == id && p.IsActive, cancellationToken);

    public async Task AddAsync(Product product, CancellationToken cancellationToken) =>
        await context.Products.AddAsync(product, cancellationToken);
}
