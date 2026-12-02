using Mycelium.Contracts.Results;
using NUnit.Framework;

namespace Mycelium.Api.TestSupport;

internal static class ResultTestExtensions
{
    public static T GetSuccessValue<T>(this Result<T> result) =>
        result.Value is T value
            ? value
            : throw new AssertionException($"Expected a success but got: {result.Value}");
}
