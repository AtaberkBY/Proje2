namespace Domain.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}
public class EntityValidationException : Exception
{
    public EntityValidationException(string message, Exception? innerException = null) : base(message, innerException) { }
}