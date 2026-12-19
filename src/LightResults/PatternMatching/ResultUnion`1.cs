#if NET11_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace LightResults.PatternMatching;

/// <summary>Exposes a result as either <see cref="Succeeded{TValue}"/> or <see cref="Failed"/> for pattern matching.</summary>
/// <typeparam name="TValue">The type of the successful value.</typeparam>
[Union]
public readonly record struct ResultUnion<TValue> : IUnion
{
    private readonly Result<TValue> _result;

    internal ResultUnion(Result<TValue> result)
    {
        _result = result;
    }

    /// <summary>Creates a view of a successful result.</summary>
    public ResultUnion(Succeeded<TValue> success)
    {
        _result = Result.Success(success.Value);
    }

    /// <summary>Creates a view of a failed result.</summary>
    public ResultUnion(Failed failure)
    {
        _result = failure.Failure.AsFailure<TValue>();
    }

    /// <summary>Always returns true because the default result represents failure.</summary>
    [SuppressMessage("Performance", "CA1822:Mark members as static", Justification = "C# union null patterns require an instance property.")]
    [SuppressMessage("Major Code Smell", "S2325:Methods and properties that don't access instance data should be static",
        Justification = "C# union null patterns require an instance property.")]
    public bool HasValue => true;

    /// <summary>Gets the boxed case. Use typed patterns or TryGetValue to avoid boxing.</summary>
    public object Value
    {
        get
        {
            if (TryGetValue(out Succeeded<TValue> success))
                return success;

            return new Failed(_result.AsFailure());
        }
    }

    /// <summary>Gets the successful case when the result succeeded.</summary>
    public bool TryGetValue(out Succeeded<TValue> success)
    {
        if (_result.IsSuccess(out var value))
        {
            success = new Succeeded<TValue>(value);
            return true;
        }

        success = default;
        return false;
    }

    /// <summary>Gets the failed case when the result failed.</summary>
    public bool TryGetValue(out Failed failure)
    {
        if (_result.IsFailure())
        {
            failure = new Failed(_result.AsFailure());
            return true;
        }

        failure = default;
        return false;
    }
}
#endif
