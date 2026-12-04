using Mycelium.Contracts.Results;

namespace Mycelium.Worker.Abstractions.Jobs;

/// <summary>Same construction as the API's <c>Result&lt;T&gt;</c>: the job's typed result, or an <see cref="Error"/>.</summary>
public union JobResult<T>(T, Error);
