namespace BootcampCLT.Domain.Entities;

public static class ProductRules
{
    public const int MaxNameLength = 120;
    public const int MaxDescriptionLength = 1000;
    public const decimal MaxPrice = 9999999999999999.99m;

    public static bool IsNameValid(string? name) =>
        !string.IsNullOrWhiteSpace(name) && name.Trim().Length <= MaxNameLength;

    public static bool IsDescriptionValid(string? description) =>
        description is null || description.Trim().Length <= MaxDescriptionLength;

    public static bool IsPriceValid(decimal price) =>
        price > 0 && price <= MaxPrice && decimal.Round(price, 2) == price;
}
