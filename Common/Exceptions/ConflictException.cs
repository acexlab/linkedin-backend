namespace ProLink.Application.Common.Exceptions;

public class ConflictException : ApplicationException
{
    public ConflictException(string message) : base(message) { }
}
