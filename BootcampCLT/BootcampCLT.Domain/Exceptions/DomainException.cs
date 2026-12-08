
namespace BootcampCLT.Domain.Exceptions;

// Representa una violación de las reglas del negocio.
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }
}