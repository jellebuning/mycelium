using System.Runtime.CompilerServices;
using Mediator;
using Microsoft.Extensions.Logging;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Endpoints.Pipelines;

public sealed class UnhandledExceptionBehavior<TMessage, TResponse>(
    ILogger<UnhandledExceptionBehavior<TMessage, TResponse>> logger
) : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
    where TResponse : struct, IUnion
{
    public async ValueTask<TResponse> Handle(TMessage message, MessageHandlerDelegate<TMessage, TResponse> next, CancellationToken cancellationToken)
    {
        try
        {
            return await next(message, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception for request {MessageName} {@Message}", typeof(TMessage).Name, message);
            return FailedResult<TResponse>.From(Error.Failure("Unexpected", "An unexpected error occurred."));
        }
    }
}
