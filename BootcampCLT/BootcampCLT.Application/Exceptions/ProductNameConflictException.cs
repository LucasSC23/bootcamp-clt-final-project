namespace BootcampCLT.Application.Exceptions;

public sealed class ProductNameConflictException : Exception
{
    public ProductNameConflictException(Exception innerException)
        : base("An active product with this name already exists.", innerException) { }
}
