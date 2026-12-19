#if NET11_0_OR_GREATER
namespace LightResults.PatternMatching;

/// <summary>The successful case of a result with a value.</summary>
/// <typeparam name="TValue">The type of the successful value.</typeparam>
/// <param name="Value">The value, including a possible null for a nullable type.</param>
public readonly record struct Succeeded<TValue>(TValue Value);
#endif
