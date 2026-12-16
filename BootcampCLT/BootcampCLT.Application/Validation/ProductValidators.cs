using BootcampCLT.Application.Commands;
using BootcampCLT.Domain.Entities;
using FluentValidation;

namespace BootcampCLT.Application.Validation;

public sealed class CreateProductValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Name).Must(ProductRules.IsNameValid).WithMessage("Name is required (maximum 120 characters).");
        RuleFor(x => x.Description).Must(ProductRules.IsDescriptionValid).WithMessage("Description maximum is 1000 characters.");
        RuleFor(x => x.Price).Must(ProductRules.IsPriceValid).WithMessage("Price must be positive with at most two decimal places.");
        RuleFor(x => x.Stock).GreaterThanOrEqualTo(0);
    }
}
public sealed class UpdateProductValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductValidator()
    {
        RuleFor(x => x.Name).Must(ProductRules.IsNameValid).WithMessage("Name is required (maximum 120 characters).");
        RuleFor(x => x.Description).Must(ProductRules.IsDescriptionValid).WithMessage("Description maximum is 1000 characters.");
        RuleFor(x => x.Price).Must(ProductRules.IsPriceValid).WithMessage("Price must be positive with at most two decimal places.");
        RuleFor(x => x.Stock).GreaterThanOrEqualTo(0);
    }
}
public sealed class PatchProductValidator : AbstractValidator<PatchProductCommand>
{
    public PatchProductValidator()
    {
        RuleFor(x => x).Must(x => x.Name is not null || x.Description is not null || x.Price.HasValue || x.Stock.HasValue)
            .WithName("Product").WithMessage("Provide at least one non-null field.");
        RuleFor(x => x.Name).Must(ProductRules.IsNameValid).When(x => x.Name is not null).WithMessage("Name is required (maximum 120 characters).");
        RuleFor(x => x.Description).Must(ProductRules.IsDescriptionValid).WithMessage("Description maximum is 1000 characters.");
        RuleFor(x => x.Price).Must(price => price.HasValue && ProductRules.IsPriceValid(price.Value))
            .When(x => x.Price.HasValue).WithMessage("Price must be positive with at most two decimal places.");
        RuleFor(x => x.Stock).Must(stock => stock >= 0).When(x => x.Stock.HasValue).WithMessage("Stock cannot be negative.");
    }
}
