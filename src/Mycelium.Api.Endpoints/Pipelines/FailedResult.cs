using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Endpoints.Pipelines;

internal static class FailedResult<TResponse>
    where TResponse : struct, IUnion
{
    private static readonly Func<Error, TResponse> Factory = CreateFactory();

    public static TResponse From(Error error) => Factory(error);

    private static Func<Error, TResponse> CreateFactory()
    {
        var constructor = typeof(TResponse).GetConstructor([typeof(Error)])
            ?? throw new InvalidOperationException($"{typeof(TResponse)} cannot be created from an {nameof(Error)}.");

        var error = Expression.Parameter(typeof(Error));
        return Expression.Lambda<Func<Error, TResponse>>(Expression.New(constructor, error), error).Compile();
    }
}
