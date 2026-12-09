using BootcampCLT.Application.Interfaces;
using BootcampCLT.Domain.Entities;
using BootcampCLT.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BootcampCLT.Infrastructure.Repositories;

// Implementa las operaciones de persistencia de productos.
public class ProductRepository : IProductRepository
{
    private readonly InventoryDbContext _context;

    // Recibe el contexto mediante inyección de dependencias.
    public ProductRepository(InventoryDbContext context)
    {
        _context = context;
    }

    // Obtiene todos los productos activos.
    public async Task<IReadOnlyList<Product>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await _context.Products
            .AsNoTracking()
            .Where(product => product.IsActive)
            .OrderBy(product => product.Name)
            .ToListAsync(cancellationToken);
    }

    // Busca un producto activo por su identificador.
    public async Task<Product?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await _context.Products
            .FirstOrDefaultAsync(
                product => product.Id == id && product.IsActive,
                cancellationToken);
    }

    // Agrega un producto al contexto.
    public async Task AddAsync(
        Product product,
        CancellationToken cancellationToken)
    {
        await _context.Products.AddAsync(
            product, cancellationToken);
    }

    // Guarda los cambios en PostgreSQL.
    public async Task SaveChangesAsync(
        CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}