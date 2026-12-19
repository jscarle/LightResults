#if NET11_0_OR_GREATER
namespace LightResults.PatternMatching;

/// <summary>Provides C# 15 pattern matching over the success and failure cases of a result.</summary>
public static class ResultPatternExtensions
{
    /// <summary>Returns a union view of the result for an exhaustive switch expression.</summary>
    public static ResultUnion AsUnion(this Result result) => new(result);

    /// <summary>Returns a union view that distinguishes successful values, including null, from failures.</summary>
    public static ResultUnion<TValue> AsUnion<TValue>(this Result<TValue> result) => new(result);
}
#endif
