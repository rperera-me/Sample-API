namespace Application.Common.Exceptions
{
    public class ExternalApiException(string message, Exception? innerException = null)
        : Exception(message, innerException);
}
