using Mycelium.Contracts.Results;
using NUnit.Framework;

namespace Mycelium.Api.TestSupport;

internal static class ResultTestExtensions
{
    extension<T>(Result<T> result)
    {
        public T GetSuccessValue() =>
            result.Value is T value
                ? value
                : throw new AssertionException($"Expected a success but got: {result.Value}");
    }
}
