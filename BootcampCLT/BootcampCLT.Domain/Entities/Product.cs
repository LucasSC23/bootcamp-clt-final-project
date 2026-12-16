using BootcampCLT.Domain.Exceptions;

namespace BootcampCLT.Domain.Entities;

// Representa un producto dentro de nuestro inventario.
public class Product
{
    // Identificación e información del producto.
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int Stock { get; private set; }

    // Estado y datos de auditoría.
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // Constructor reservado para Entity Framework Core.
    private Product()
    {
    }

    // Constructor utilizado para registrar nuevos productos.
    public Product(
        string name,
        string? description,
        decimal price,
        int stock)
    {
        Validate(name, description, price, stock);

        Id = Guid.NewGuid();
        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        Price = price;
        Stock = stock;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    // Actualiza los datos de un producto existente.
    public void Update(
        string name,
        string? description,
        decimal price,
        int stock)
    {
        Validate(name, description, price, stock);

        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        Price = price;
        Stock = stock;
        UpdatedAt = DateTime.UtcNow;
    }

    // Realiza una eliminación lógica del producto.
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    // Garantiza el cumplimiento de las reglas de negocio.
    private static void Validate(
        string name,
        string? description,
        decimal price,
        int stock)
    {
        if (!ProductRules.IsNameValid(name))
        {
            throw new DomainException(
                "Product name is required and must have at most 120 characters.");
        }

        if (!ProductRules.IsDescriptionValid(description))
            throw new DomainException("Description must have at most 1000 characters.");

        if (!ProductRules.IsPriceValid(price))
        {
            throw new DomainException(
                "Price must be positive, within numeric(18,2), and have at most two decimal places.");
        }

        if (stock < 0)
        {
            throw new DomainException(
                "Stock cannot be negative.");
        }
    }
}
