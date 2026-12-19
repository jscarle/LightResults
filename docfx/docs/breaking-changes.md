# What's new in v11.1

- C# 15 consumers targeting .NET 11 can opt into [exhaustive result matching](getting-started.md#exhaustive-matching-with-c-15).
- A null error, a null entry in an error collection, or a null metadata key is rejected at construction. Empty collections remain valid.
- On a default result, `HasError<IError>()` now finds the same `Error.Empty` exposed by `Errors`.
- For nonempty collections, `HasError<Error>()` now requires an actual `Error` or derived instance. For an explicitly empty failure,
  `HasError<Error>(out var error)` retains its `Error.Empty` fallback and `HasError<IError>()` returns false.

## What's new in v11.0

LightResults 11.0 adds .NET 11 support and continues to target .NET 8.0, .NET 9.0, and .NET 10.0.

### Collection immutability

- Failure results snapshot caller-provided error collections. Changing the original collection no longer changes an existing result.
- `Error` snapshots caller-provided metadata dictionaries, including dictionaries assigned through the `Metadata` initializer.
  Metadata values and individual error objects are not cloned.
- Error metadata equality uses ordinal key comparisons and ignores entry order.

Applications that previously changed a result by modifying its original collections should create a new result instead.

## What's new in v9.0

LightResults builds on the redesigned API introduced in v9.0. If you're upgrading from v8.0, the following notes still apply and outline the breaking
changes between those versions.

The API for LightResults was completely redesigned for v9.0 to improve performance and remove any potential pits of failure caused by the prior version's use
of properties that could result in exceptions being thrown when values were accessed without checking the state of the result. Thus, there are several breaking
changes, detailed below, that developers must be aware of when upgrading from v8.0 to v9.0.

### Breaking changes between v8.0 and v9.0

- Factory methods for creating generic results have changed names.
    - `Result.Ok()` has been renamed to `Result.Success()`.
    - `Result.Fail()` has been renamed to `Result.Failure()`.
- Factory methods for creating results with values have changed names and type to allow omitting the type when it is known.
    - `Result<TValue>.Ok()` has been renamed and moved to `Result.Success<TValue>()`.
    - `Result<TValue>.Fail()` has been renamed to `Result.Failure<TValue>()`.
- The `Value` and `Error` properties have been removed.
    - `result.Value` has been replaced by `result.IsSuccess(out var value)`.
    - `result.Error` has been replaced by `result.IsFailure(out var error)`.
- Several constructors of the `Error` type have been removed or have changed.
    - `Error((string Key, object Value) metadata)` has been removed.
    - `Error(IDictionary<string, object> metadata)` has been removed.
    - `Error(string message, IDictionary<string, object> metadata)` has been changed to
      `Error(string message, IReadOnlyDictionary<string, object> metadata)`.

### Migrating

The following steps in the following order will reduce the amount of manual work required to migrate and refactor code to use the new API.

1. Find and replace all instances of `Result.Ok(` with `Result.Success(`.
2. Find and replace all instances of `Result.Fail(` with `Result.Failure(`.
3. Regex find and replace all instances of `Result(<[^>]+>)\.Ok\(` with `Result.Success$1(`.
4. Regex find and replace all instances of `Result(<[^>]+>)\.Fail\(` with `Result.Failure$1(`.
5. Find and replace all instances of `.IsSuccess` with `IsSuccess(out var value)`.
6. Find and replace all instances of `.IsFailed` with `IsFailure(out var error)`.
7. Find instances of `result.Value` and refactor them to the use the `value` exposed by the `IsSuccess()` method.
8. Find instances of `result.Error` and refactor them to the use the `error` exposed by the `IsFailure()` method.

### New method overloads and property initializers

- New overloads have been added for `KeyValuePair<string, object>` metadata.
    - `Result.Failure(string errorMessage, KeyValuePair<string, object> metadata)` has been added.
    - `Result.Failure<TValue>(string errorMessage, KeyValuePair<string, object> metadata)` has been added.
- New overloads have been added to simplify handling exceptions.
    - `Result.Failure(Exception ex)` has been added.
    - `Result.Failure(string errorMessage, Exception ex)` has been added.
    - `Result.Failure<TValue>(Exception ex)` has been added.
    - `Result.Failure<TValue>(string errorMessage, Exception ex)` has been added.
- New overloads where added to access the value.
    - `result.IsSuccess(out TValue value)` has been added.
    - `result.IsFailure(out IError error, out TValue value)` has been added.
- New overloads where added to access the first error.
    - `result.IsFailure(out IError error)` has been added.
    - `result.IsSuccess(out TValue value, out IError error)` has been added.
    - `result.HasError<TError>(out TError error)` has been added.
- New property initializers where added to `Error`.
    - `Message { get; }` has changed to `Message { get; init; }`.
    - `Metadata { get; }` has changed to `Metadata { get; init; }`.
    - `Error(Exception exception)` has been added.
    - `Error(string message, Exception exception)` has been added.
    - `Error.Empty` is now publicly accessible.
    - `Exception { get; }` has been added to both `Error` and `IError`.
- New helper methods were added to convert failed results.
    - `result.AsFailure()` and `result.AsFailure<T>()` convert an existing result into a failure result of another type.
- Additional `Error` constructors were introduced for metadata collections.
    - `Error(string message, KeyValuePair<string, object?> metadata)` has been added.
    - `Error(string message, IEnumerable<KeyValuePair<string, object?>> metadata)` has been added.
