using BootcampCLT.Domain.Exceptions;

namespace BootcampCLT.Application.Policies;

// Centraliza la politica configurable de stock.
public sealed class StockPolicy : IStockPolicy
{
    public int MinimumStock { get; }

    public StockPolicy(int minimumStock)
    {
        // Valida la configuracion recibida.
        if (minimumStock < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(minimumStock),
                "Minimum stock cannot be negative.");
        }

        MinimumStock = minimumStock;
    }

    // Verifica el cumplimiento de la politica de stock.
    public void Validate(int stock)
    {
        if (stock < MinimumStock)
        {
            throw new DomainException(
                $"Stock must be at least {MinimumStock} units.");
        }
    }
}
