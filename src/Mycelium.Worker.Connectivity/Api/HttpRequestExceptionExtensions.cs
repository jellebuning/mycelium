namespace Mycelium.Worker.Connectivity.Api;

public static class HttpRequestExceptionExtensions
{
    extension(HttpRequestException exception)
    {
        /// <summary>The call never reached the API (connection refused, name not resolved): nothing was sent, so repeating it is safe.</summary>
        public bool IsApiUnreachable => exception.HttpRequestError is HttpRequestError.ConnectionError or HttpRequestError.NameResolutionError;
    }
}
