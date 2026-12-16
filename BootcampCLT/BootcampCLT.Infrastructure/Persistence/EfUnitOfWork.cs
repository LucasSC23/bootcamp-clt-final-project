using BootcampCLT.Application.Exceptions;
using BootcampCLT.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace BootcampCLT.Infrastructure.Persistence;

public sealed class EfUnitOfWork(InventoryDbContext context) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException pg
            && pg.SqlState == PostgresErrorCodes.UniqueViolation
            && pg.ConstraintName == "UX_Products_ActiveName")
        {
            // Traduce una restricción de persistencia a un error de aplicación.
            throw new ProductNameConflictException(ex);
        }
    }
}
