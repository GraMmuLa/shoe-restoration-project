namespace ShoeRestorationProject.Common.Exceptions;

public class BadRequestException : Exception
{
    public BadRequestException(string message = "Bad Request") : base(message)
    { }
    
    public BadRequestException(Exception innerException, string message = "Bad Request") :
        base(message, innerException) { }
}