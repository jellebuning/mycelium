namespace Mycelium.Contracts.Results;

public static class ResultExtensions
{
    extension<T>(Result<T> result)
    {
        public bool IsSuccess => result.Value is not (null or Error);

        public Error? Error => result.Value as Error;
    }
}
