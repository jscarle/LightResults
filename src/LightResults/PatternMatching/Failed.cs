#if NET11_0_OR_GREATER
namespace LightResults.PatternMatching;

/// <summary>The failed case of a result, retaining its complete error collection.</summary>
public readonly record struct Failed
{
    internal Failed(Result failure)
    {
        Failure = failure;
    }

    /// <summary>Gets the failure for inspection or propagation to another result type.</summary>
    public Result Failure { get; }
}
#endif
