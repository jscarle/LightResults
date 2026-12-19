using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using LightResults.Common;

namespace LightResults;

/// <summary>Represents a result.</summary>
public readonly struct Result : IEquatable<Result>,
    IActionableResult<Result>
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

    private static readonly Result SuccessResult = new(true);
    internal static readonly Result FailureResult = new(Error.DefaultErrorList);
    private readonly bool _isSuccess = false;
    private readonly IReadOnlyList<IError>? _errors;

    private Result(bool isSuccess)
    {
        _isSuccess = isSuccess;
    }

    private Result(IError error)
    {
        _errors = new SingleItemErrorList(error);
    }

    private Result(IEnumerable<IError> errors)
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

    /// <summary>Creates a success result.</summary>
    /// <returns>A new instance of <see cref="Result"/> representing a success result.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result Success()
    {
        return SuccessResult;
    }

    /// <summary>Creates a success result with the specified value.</summary>
    /// <param name="value">The value to include in the result.</param>
    /// <typeparam name="TValue">The type of the value of the result.</typeparam>
    /// <returns>A new instance of <see cref="Result{TValue}"/> representing a success result with the specified value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result<TValue> Success<TValue>(TValue value)
    {
        return new Result<TValue>(value);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsSuccess()
    {
        return _isSuccess;
    }

    /// <summary>Creates a failure result.</summary>
    /// <returns>A new instance of <see cref="Result"/> representing a failure result.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result Failure()
    {
        return FailureResult;
    }

    /// <summary>Creates a failure result with the given error message.</summary>
    /// <param name="errorMessage">The error message associated with the failure.</param>
    /// <returns>A new instance of <see cref="Result"/> representing a failure result with the specified error message.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result Failure(string errorMessage)
    {
        var error = new Error(errorMessage);
        return new Result(error);
    }

    /// <summary>Creates a failure result with the given error message and metadata.</summary>
    /// <param name="errorMessage">The error message associated with the failure.</param>
    /// <param name="metadata">The metadata associated with the failure.</param>
    /// <returns>A new instance of <see cref="Result"/> representing a failure result with the specified error message and metadata.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result Failure(string errorMessage, (string Key, object? Value) metadata)
    {
        var error = new Error(errorMessage, metadata);
        return new Result(error);
    }

    /// <summary>Creates a failure result with the given error message and metadata.</summary>
    /// <param name="errorMessage">The error message associated with the failure.</param>
    /// <param name="metadata">The metadata associated with the failure.</param>
    /// <returns>A new instance of <see cref="Result"/> representing a failure result with the specified error message and metadata.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result Failure(string errorMessage, KeyValuePair<string, object?> metadata)
    {
        var error = new Error(errorMessage, metadata);
        return new Result(error);
    }

    /// <summary>Creates a failure result with the given error message and metadata.</summary>
    /// <param name="errorMessage">The error message associated with the failure.</param>
    /// <param name="metadata">The metadata associated with the failure.</param>
    /// <returns>A new instance of <see cref="Result"/> representing a failure result with the specified error message and metadata.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result Failure(string errorMessage, IReadOnlyDictionary<string, object?> metadata)
    {
        var error = new Error(errorMessage, metadata);
        return new Result(error);
    }

    /// <summary>Creates a failure result with the specified message and a snapshot of the metadata span.</summary>
    /// <param name="errorMessage">The error message associated with the failure.</param>
    /// <param name="metadata">The metadata entries to snapshot.</param>
    /// <returns>A failure result containing an error with the specified metadata.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result Failure(string errorMessage, ReadOnlySpan<KeyValuePair<string, object?>> metadata)
    {
        var error = new Error(errorMessage, metadata);
        return new Result(error);
    }

    /// <summary>Creates a failure result with the given exception.</summary>
    /// <param name="ex">The <see cref="Exception"/> associated with the failure, if any.</param>
    /// <returns>A new instance of <see cref="Result"/> representing a failure result with the specified exception.</returns>
    /// <remarks>The exception is added to the error <see cref="Error.Metadata"/> under the key of "Exception" and the error <see cref="Error.Message"/> is set to that of the exception.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result Failure(Exception? ex)
    {
        var error = new Error(ex);
        return new Result(error);
    }

    /// <summary>Creates a failure result with the given error message and exception.</summary>
    /// <param name="errorMessage">The error message associated with the failure.</param>
    /// <param name="ex">The <see cref="Exception"/> associated with the failure, if any.</param>
    /// <returns>A new instance of <see cref="Result"/> representing a failure result with the specified error message and exception.</returns>
    /// <remarks>The exception is added to the error <see cref="Error.Metadata"/> under the key of "Exception".</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result Failure(string errorMessage, Exception? ex)
    {
        var error = new Error(errorMessage, ex);
        return new Result(error);
    }

    /// <summary>Creates a failure result with the given error.</summary>
    /// <param name="error">The error associated with the failure.</param>
    /// <returns>A new instance of <see cref="Result"/> representing a failure result with the specified error.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result Failure(IError error)
    {
        return new Result(error);
    }

    /// <summary>Creates a failure result with the given errors.</summary>
    /// <param name="errors">A collection of errors associated with the failure.</param>
    /// <returns>A new instance of <see cref="Result"/> representing a failure result with the specified errors.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result Failure(IEnumerable<IError> errors)
    {
        return new Result(errors);
    }

    /// <summary>Creates a failure result with the given errors.</summary>
    /// <param name="errors">A collection of errors associated with the failure.</param>
    /// <returns>A new instance of <see cref="Result"/> representing a failure result with the specified errors.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result Failure(IReadOnlyList<IError> errors)
    {
        return new Result((IEnumerable<IError>)errors);
    }

    /// <summary>Creates a failure result from a snapshot of the error span.</summary>
    /// <param name="errors">The errors to snapshot.</param>
    /// <returns>A failure result containing the specified errors in their original order.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result Failure(ReadOnlySpan<IError> errors)
    {
        return new Result(errors);
    }

    /// <summary>Creates a failure result.</summary>
    /// <typeparam name="TValue">The type of the value of the result.</typeparam>
    /// <returns>A new instance of <see cref="Result{TValue}"/> representing a failure result.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result<TValue> Failure<TValue>()
    {
        return Result<TValue>.FailureResult;
    }

    /// <summary>Creates a failure result with the given error message.</summary>
    /// <param name="errorMessage">The error message associated with the failure.</param>
    /// <typeparam name="TValue">The type of the value of the result.</typeparam>
    /// <returns>A new instance of <see cref="Result{TValue}"/> representing a failure result with the specified error message.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result<TValue> Failure<TValue>(string errorMessage)
    {
        var error = new Error(errorMessage);
        return new Result<TValue>(error);
    }

    /// <summary>Creates a failure result with the given error message and metadata.</summary>
    /// <param name="errorMessage">The error message associated with the failure.</param>
    /// <param name="metadata">The metadata associated with the failure.</param>
    /// <typeparam name="TValue">The type of the value of the result.</typeparam>
    /// <returns>A new instance of <see cref="Result{TValue}"/> representing a failure result with the specified error message and metadata.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result<TValue> Failure<TValue>(string errorMessage, (string Key, object? Value) metadata)
    {
        var error = new Error(errorMessage, metadata);
        return new Result<TValue>(error);
    }

    /// <summary>Creates a failure result with the given error message and metadata.</summary>
    /// <param name="errorMessage">The error message associated with the failure.</param>
    /// <param name="metadata">The metadata associated with the failure.</param>
    /// <typeparam name="TValue">The type of the value of the result.</typeparam>
    /// <returns>A new instance of <see cref="Result{TValue}"/> representing a failure result with the specified error message and metadata.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result<TValue> Failure<TValue>(string errorMessage, KeyValuePair<string, object?> metadata)
    {
        var error = new Error(errorMessage, metadata);
        return new Result<TValue>(error);
    }

    /// <summary>Creates a failure result with the given error message and metadata.</summary>
    /// <param name="errorMessage">The error message associated with the failure.</param>
    /// <param name="metadata">The metadata associated with the failure.</param>
    /// <typeparam name="TValue">The type of the value of the result.</typeparam>
    /// <returns>A new instance of <see cref="Result{TValue}"/> representing a failure result with the specified error message and metadata.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result<TValue> Failure<TValue>(string errorMessage, IReadOnlyDictionary<string, object?> metadata)
    {
        var error = new Error(errorMessage, metadata);
        return new Result<TValue>(error);
    }

    /// <summary>Creates a failure result with the specified message and a snapshot of the metadata span.</summary>
    /// <param name="errorMessage">The error message associated with the failure.</param>
    /// <param name="metadata">The metadata entries to snapshot.</param>
    /// <typeparam name="TValue">The type of the value of the result.</typeparam>
    /// <returns>A failure result containing an error with the specified metadata.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result<TValue> Failure<TValue>(string errorMessage, ReadOnlySpan<KeyValuePair<string, object?>> metadata)
    {
        var error = new Error(errorMessage, metadata);
        return new Result<TValue>(error);
    }

    /// <summary>Creates a failure result with the given exception.</summary>
    /// <param name="ex">The <see cref="Exception"/> associated with the failure, if any.</param>
    /// <returns>A new instance of <see cref="Result{TValue}"/> representing a failure result with the specified exception.</returns>
    /// <remarks>The exception is added to the error <see cref="Error.Metadata"/> under the key of "Exception" and the error <see cref="Error.Message"/> is set to that of the exception.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result<TValue> Failure<TValue>(Exception? ex)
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
    public static Result<TValue> Failure<TValue>(string errorMessage, Exception? ex)
    {
        var error = new Error(errorMessage, ex);
        return new Result<TValue>(error);
    }

    /// <summary>Creates a failure result with the given error.</summary>
    /// <param name="error">The error associated with the failure.</param>
    /// <typeparam name="TValue">The type of the value of the result.</typeparam>
    /// <returns>A new instance of <see cref="Result{TValue}"/> representing a failure result with the specified error.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result<TValue> Failure<TValue>(IError error)
    {
        return new Result<TValue>(error);
    }

    /// <summary>Creates a failure result with the given errors.</summary>
    /// <param name="errors">A collection of errors associated with the failure.</param>
    /// <typeparam name="TValue">The type of the value of the result.</typeparam>
    /// <returns>A new instance of <see cref="Result{TValue}"/> representing a failure result with the specified errors.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result<TValue> Failure<TValue>(IEnumerable<IError> errors)
    {
        return new Result<TValue>(errors);
    }

    /// <summary>Creates a failure result with the given errors.</summary>
    /// <param name="errors">A collection of errors associated with the failure.</param>
    /// <typeparam name="TValue">The type of the value of the result.</typeparam>
    /// <returns>A new instance of <see cref="Result{TValue}"/> representing a failure result with the specified errors.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result<TValue> Failure<TValue>(IReadOnlyList<IError> errors)
    {
        return new Result<TValue>((IEnumerable<IError>)errors);
    }

    /// <summary>Creates a failure result from a snapshot of the error span.</summary>
    /// <param name="errors">The errors to snapshot.</param>
    /// <typeparam name="TValue">The type of the value of the result.</typeparam>
    /// <returns>A failure result containing the specified errors in their original order.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result<TValue> Failure<TValue>(ReadOnlySpan<IError> errors)
    {
        return new Result<TValue>(errors);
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
        // ReSharper disable once PreferConcreteValueOverDefault
        // Easier to refactor if this changes.
        if (_isSuccess)
            error = default;
        else if (_errors is not null && _errors.Count > 0)
            error = _errors[0];
        else
            error = Error.Empty;

        return !_isSuccess;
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

    /// <summary>Implicitly converts an <see cref="Error"/> to a failure <see cref="Result{TValue}"/>.</summary>
    /// <param name="error">The error to convert into a failure result.</param>
    /// <returns>A new instance of <see cref="Result{TValue}"/> representing a failure result with the specified error.</returns>
    [SuppressMessage("Usage", "CA2225: Operator overloads have named alternates", Justification = "We don't want to expose named alternates in this case.")]
    public static implicit operator Result(Error error)
    {
        return new Result(error);
    }

    /// <summary>Converts the current <see cref="Result{TValue}"/> to a failure <see cref="Result"/>.</summary>
    /// <returns>A new instance of <see cref="Result"/> containing the same error as the <see cref="Result{TValue}"/>, if any.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Result AsFailure()
    {
        if (_errors is not null)
            return new Result(_errors);

        return FailureResult;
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

    /// <summary>Determines whether two <see cref="Result"/> instances are equal.</summary>
    /// <param name="other">The <see cref="Result"/> instance to compare with this instance.</param>
    /// <returns><c>true</c> if the specified <see cref="Result"/> is equal to this instance; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(in Result other)
    {
        return _isSuccess == other._isSuccess && Equals(_errors, other._errors);
    }

    /// <summary>Determines whether the specified object is equal to this instance.</summary>
    /// <param name="obj">The object to compare with this instance.</param>
    /// <returns><c>true</c> if the specified object is equal to this instance; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj)
    {
        return obj is Result other && Equals(in other);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    bool IEquatable<Result>.Equals(Result other)
    {
        return Equals(in other);
    }

    /// <summary>Returns the hash code for this instance.</summary>
    /// <returns>A 32-bit signed integer hash code.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode()
    {
        return HashCode.Combine(_isSuccess, _errors);
    }

    /// <summary>Determines whether two <see cref="Result"/> instances are equal.</summary>
    /// <param name="left">The first <see cref="Result"/> instance to compare.</param>
    /// <param name="right">The second <see cref="Result"/> instance to compare.</param>
    /// <returns><c>true</c> if the specified <see cref="Result"/> instances are equal; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(in Result left, in Result right)
    {
        return left.Equals(in right);
    }

    /// <summary>Determines whether two <see cref="Result"/> instances are not equal.</summary>
    /// <param name="left">The first <see cref="Result"/> instance to compare.</param>
    /// <param name="right">The second <see cref="Result"/> instance to compare.</param>
    /// <returns><c>true</c> if the specified <see cref="Result"/> instances are not equal; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(in Result left, in Result right)
    {
        return !left.Equals(in right);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override string ToString()
    {
        if (_isSuccess)
            return StringHelper.ResultSuccessString;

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
