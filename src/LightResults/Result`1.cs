using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using LightResults.Common;

namespace LightResults;

// ReSharper disable StaticMemberInGenericType
/// <summary>Represents a result.</summary>
/// <typeparam name="TValue">The type of the value of the result.</typeparam>
public readonly struct Result<TValue> : IEquatable<Result<TValue>>,
    IActionableResult<TValue, Result<TValue>>
{
    /// <inheritdoc/>
    public IReadOnlyCollection<IError> Errors
    {
        get
        {
            if (_errors is not null)
                return _errors;

            if (_isSuccess)
                return Error.EmptyErrorList;

            return Error.DefaultErrorList;
        }
    }

    internal static readonly Result<TValue> FailureResult = new(Error.DefaultErrorList);
    private readonly bool _isSuccess = false;
    private readonly IReadOnlyList<IError>? _errors;
    private readonly TValue? _valueOrDefault;

    internal Result(TValue value)
    {
        _isSuccess = true;
        _valueOrDefault = value;
    }

    internal Result(IError error)
    {
        _errors = new SingleItemErrorList(error);
    }

    internal Result(IEnumerable<IError> errors)
    {
        _errors = ErrorList.CreateSnapshot(errors);
    }

    internal Result(ReadOnlySpan<IError> errors)
    {
        _errors = ErrorList.CreateSnapshot(errors);
    }

    internal Result(IReadOnlyList<IError> ownedErrors)
    {
        _errors = ownedErrors;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsSuccess()
    {
        return _isSuccess;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsSuccess([MaybeNullWhen(false)] out TValue value)
    {
        value = _valueOrDefault;
        return _isSuccess;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsSuccess([MaybeNullWhen(false)] out TValue value, [MaybeNullWhen(true)] out IError error)
    {
        if (_isSuccess)
        {
            value = _valueOrDefault;
            error = null;
        }
        else
        {
            value = default;
            error = _errors is not null && _errors.Count > 0 ? _errors[0] : Error.Empty;
        }

        return _isSuccess;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsFailure()
    {
        return !_isSuccess;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsFailure([MaybeNullWhen(false)] out IError error)
    {
        if (_isSuccess)
            error = null;
        else if (_errors is not null && _errors.Count > 0)
            error = _errors[0];
        else
            error = Error.Empty;

        return !_isSuccess;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsFailure([MaybeNullWhen(false)] out IError error, [MaybeNullWhen(true)] out TValue value)
    {
        if (_isSuccess)
        {
            value = _valueOrDefault;
            error = null;
        }
        else
        {
            value = default;
            if (_errors is not null && _errors.Count > 0)
                error = _errors[0];
            else
                error = Error.Empty;
        }

        return !_isSuccess;
    }

    /// <summary>Creates a success result with the specified value.</summary>
    /// <param name="value">The value to include in the result.</param>
    /// <returns>A new instance of <see cref="Result{TValue}"/> representing a success result with the specified value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Result<TValue> IActionableResult<TValue, Result<TValue>>.Success(TValue value)
    {
        return new Result<TValue>(value);
    }

    /// <summary>Creates a failure result.</summary>
    /// <returns>A new instance of <see cref="Result{TValue}"/> representing a failure result.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Result<TValue> IActionableResult<TValue, Result<TValue>>.Failure()
    {
        return FailureResult;
    }

    /// <summary>Creates a failure result with the given error message.</summary>
    /// <param name="errorMessage">The error message associated with the failure.</param>
    /// <returns>A new instance of <see cref="Result{TValue}"/> representing a failure result with the specified error message.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Result<TValue> IActionableResult<TValue, Result<TValue>>.Failure(string errorMessage)
    {
        var error = new Error(errorMessage);
        return new Result<TValue>(error);
    }

    /// <summary>Creates a failure result with the given error message and metadata.</summary>
    /// <param name="errorMessage">The error message associated with the failure.</param>
    /// <param name="metadata">The metadata associated with the failure.</param>
    /// <returns>A new instance of <see cref="Result{TValue}"/> representing a failure result with the specified error message.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Result<TValue> IActionableResult<TValue, Result<TValue>>.Failure(string errorMessage, (string Key, object? Value) metadata)
    {
        var error = new Error(errorMessage, metadata);
        return new Result<TValue>(error);
    }

    /// <summary>Creates a failure result with the given error message and metadata.</summary>
    /// <param name="errorMessage">The error message associated with the failure.</param>
    /// <param name="metadata">The metadata associated with the failure.</param>
    /// <returns>A new instance of <see cref="Result{TValue}"/> representing a failure result with the specified error message.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Result<TValue> IActionableResult<TValue, Result<TValue>>.Failure(string errorMessage, KeyValuePair<string, object?> metadata)
    {
        var error = new Error(errorMessage, metadata);
        return new Result<TValue>(error);
    }

    /// <summary>Creates a failure result with the given error message and metadata.</summary>
    /// <param name="errorMessage">The error message associated with the failure.</param>
    /// <param name="metadata">The metadata associated with the failure.</param>
    /// <returns>A new instance of <see cref="Result{TValue}"/> representing a failure result with the specified error message.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Result<TValue> IActionableResult<TValue, Result<TValue>>.Failure(string errorMessage, IReadOnlyDictionary<string, object?> metadata)
    {
        var error = new Error(errorMessage, metadata);
        return new Result<TValue>(error);
    }

    /// <summary>Creates a failure result with the given exception.</summary>
    /// <param name="ex">The <see cref="Exception"/> associated with the failure, if any.</param>
    /// <returns>A new instance of <see cref="Result{TValue}"/> representing a failure result with the specified exception.</returns>
    /// <remarks>The exception is added to the error <see cref="Error.Metadata"/> under the key of "Exception" and the error <see cref="Error.Message"/> is set to that of the exception.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Result<TValue> IActionableResult<TValue, Result<TValue>>.Failure(Exception? ex)
    {
        var error = new Error(ex);
        return new Result<TValue>(error);
    }

    /// <summary>Creates a failure result with the given error message and exception.</summary>
    /// <param name="errorMessage">The error message associated with the failure.</param>
    /// <param name="ex">The <see cref="Exception"/> associated with the failure, if any.</param>
    /// <returns>A new instance of <see cref="Result{TValue}"/> representing a failure result with the specified error message and exception.</returns>
    /// <remarks>The exception is added to the error <see cref="Error.Metadata"/> under the key of "Exception".</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Result<TValue> IActionableResult<TValue, Result<TValue>>.Failure(string errorMessage, Exception? ex)
    {
        var error = new Error(errorMessage, ex);
        return new Result<TValue>(error);
    }

    /// <summary>Creates a failure result with the given error.</summary>
    /// <param name="error">The error associated with the failure.</param>
    /// <returns>A new instance of <see cref="Result{TValue}"/> representing a failure result with the specified error.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Result<TValue> IActionableResult<TValue, Result<TValue>>.Failure(IError error)
    {
        return new Result<TValue>(error);
    }

    /// <summary>Creates a failure result with the given errors.</summary>
    /// <param name="errors">A collection of errors associated with the failure.</param>
    /// <returns>A new instance of <see cref="Result{TValue}"/> representing a failure result with the specified errors.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Result<TValue> IActionableResult<TValue, Result<TValue>>.Failure(IEnumerable<IError> errors)
    {
        return new Result<TValue>(errors);
    }

    /// <summary>Creates a failure result with the given errors.</summary>
    /// <param name="errors">A collection of errors associated with the failure.</param>
    /// <returns>A new instance of <see cref="Result{TValue}"/> representing a failure result with the specified errors.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Result<TValue> IActionableResult<TValue, Result<TValue>>.Failure(IReadOnlyList<IError> errors)
    {
        return new Result<TValue>((IEnumerable<IError>)errors);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool HasError<TError>()
        where TError : IError
    {
        return HasError<TError>(out _);
    }

    /// <inheritdoc/>
    public bool HasError<TError>([MaybeNullWhen(false)] out TError error)
        where TError : IError
    {
        if (_isSuccess)
        {
            error = default;
            return false;
        }

        var errors = _errors ?? Error.DefaultErrorList;
        return ErrorList.TryGetError(errors, out error);
    }

    /// <summary>Implicitly converts a value to a success <see cref="Result{TValue}"/>.</summary>
    /// <param name="value">The value to convert into a success result.</param>
    /// <returns>A new instance of <see cref="Result{TValue}"/> representing a success result with the specified value.</returns>
    [SuppressMessage("Usage", "CA2225: Operator overloads have named alternates", Justification = "We don't want to expose named alternates in this case.")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Result<TValue>(TValue value)
    {
        return new Result<TValue>(value);
    }

    /// <summary>Implicitly converts an <see cref="Error"/> to a failure <see cref="Result{TValue}"/>.</summary>
    /// <param name="error">The error to convert into a failure result.</param>
    /// <returns>A new instance of <see cref="Result{TValue}"/> representing a failure result with the specified error.</returns>
    [SuppressMessage("Usage", "CA2225: Operator overloads have named alternates", Justification = "We don't want to expose named alternates in this case.")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Result<TValue>(Error error)
    {
        return new Result<TValue>(error);
    }

    /// <summary>Converts the current <see cref="Result{TValue}"/> to a failure <see cref="Result"/>.</summary>
    /// <returns>A new instance of <see cref="Result"/> containing the same error as the <see cref="Result{TValue}"/>, if any.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Result AsFailure()
    {
        if (_errors is not null)
            return new Result(_errors);

        return Result.FailureResult;
    }

    /// <summary>Converts the current <see cref="Result{TValue}"/> to a failure <see cref="Result{TDestination}"/>.</summary>
    /// <returns>A new instance of <see cref="Result{TDestination}"/> containing the same error as the <see cref="Result{TValue}"/>, if any.</returns>
    /// <typeparam name="TDestination">The type of the value of the failure result.</typeparam>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Result<TDestination> AsFailure<TDestination>()
    {
        if (_errors is not null)
            return new Result<TDestination>(_errors);

        return Result<TDestination>.FailureResult;
    }

    /// <summary>Determines whether two <see cref="Result{TValue}"/> instances are equal.</summary>
    /// <param name="other">The <see cref="Result{TValue}"/> instance to compare with this instance.</param>
    /// <returns><c>true</c> if the specified <see cref="Result{TValue}"/> is equal to this instance; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(in Result<TValue> other)
    {
        return _isSuccess == other._isSuccess
            && Equals(_errors, other._errors)
            && EqualityComparer<TValue?>.Default.Equals(_valueOrDefault, other._valueOrDefault);
    }

    /// <summary>Determines whether the specified object is equal to this instance.</summary>
    /// <param name="obj">The object to compare with this instance.</param>
    /// <returns><c>true</c> if the specified object is equal to this instance; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj)
    {
        return obj is Result<TValue> other && Equals(in other);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    bool IEquatable<Result<TValue>>.Equals(Result<TValue> other)
    {
        return Equals(in other);
    }

    /// <summary>Returns the hash code for this instance.</summary>
    /// <returns>A 32-bit signed integer hash code.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode()
    {
        return HashCode.Combine(_isSuccess, _errors, _valueOrDefault);
    }

    /// <summary>Determines whether two <see cref="Result{TValue}"/> instances are equal.</summary>
    /// <param name="left">The first <see cref="Result{TValue}"/> instance to compare.</param>
    /// <param name="right">The second <see cref="Result{TValue}"/> instance to compare.</param>
    /// <returns><c>true</c> if the specified <see cref="Result{TValue}"/> instances are equal; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(in Result<TValue> left, in Result<TValue> right)
    {
        return left.Equals(in right);
    }

    /// <summary>Determines whether two <see cref="Result{TValue}"/> instances are not equal.</summary>
    /// <param name="left">The first <see cref="Result{TValue}"/> instance to compare.</param>
    /// <param name="right">The second <see cref="Result{TValue}"/> instance to compare.</param>
    /// <returns><c>true</c> if the specified <see cref="Result{TValue}"/> instances are not equal; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(in Result<TValue> left, in Result<TValue> right)
    {
        return !left.Equals(in right);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override string ToString()
    {
        if (_isSuccess)
            return StringHelper.GetResultValueString(_valueOrDefault);

        var errors = _errors;
        if (errors is null || ReferenceEquals(errors, Error.DefaultErrorList))
            return StringHelper.ResultFailureString;

        if (errors.Count > 0)
        {
            var errorMessage = errors[0].Message;
            if (errorMessage.Length > 0)
                return StringHelper.GetResultErrorString(errorMessage);
        }

        return StringHelper.ResultFailureString;
    }
}
