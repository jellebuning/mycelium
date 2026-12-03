using System.Runtime.CompilerServices;
using FluentValidation;
using Mediator;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Endpoints.Pipelines;

public sealed class ValidationBehavior<TMessage, TResponse>(IEnumerable<IValidator<TMessage>> validators)
    : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
    where TResponse : struct, IUnion
{
    public async ValueTask<TResponse> Handle(TMessage message, MessageHandlerDelegate<TMessage, TResponse> next, CancellationToken cancellationToken)
    {
        var context = new ValidationContext<TMessage>(message);

        var failures = new List<FluentValidation.Results.ValidationFailure>();
        foreach (var validator in validators)
        {
            var result = await validator.ValidateAsync(context, cancellationToken);
            failures.AddRange(result.Errors);
        }

        if (failures.Count == 0)
        {
            return await next(message, cancellationToken);
        }

        var error = failures.Select(failure => failure.CustomState).OfType<Error>().FirstOrDefault();
        if (error is not null)
        {
            return FailedResult<TResponse>.From(error);
        }

        var fieldErrors = failures
            .GroupBy(failure => failure.PropertyName, failure => failure.ErrorMessage)
            .ToDictionary(group => group.Key, group => group.ToArray());

        return FailedResult<TResponse>.From(Error.Validation("Validation.Failed", "One or more validation errors occurred.", fieldErrors));
    }
}
