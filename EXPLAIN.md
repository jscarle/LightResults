# LightResults API Overview

LightResults implements a lightweight Result Pattern for .NET. It provides immutable types to represent success or failure states without throwing exceptions and targets modern frameworks with AOT compatibility.

## Namespaces
- `LightResults` – contains `Result`, `Result<TValue>`, `Error`, `IResult`, `IResult<TValue>` and `IError`.
- `LightResults.Common` – defines `IActionableResult<TResult>` and `IActionableResult<TValue, TResult>`; these static-abstract interfaces are available on the library's supported frameworks.
- `LightResults.PatternMatching` – provides the opt-in `AsUnion()` extension methods for C# 15 on .NET 11.

## Core Types

### `Result` (readonly struct)
Represents a success or failure without a value.
Constructors are private or internal – no public constructors exist. Use the static factory methods below to create instances.

Static factory methods returning `Result`:
- `Result.Success()` – create a success instance.
- `Result.Failure()` – failure with an empty error.
- `Result.Failure(string message)`
- `Result.Failure(string message, (string Key, object? Value) metadata)`
- `Result.Failure(string message, KeyValuePair<string, object?> metadata)`
- `Result.Failure(string message, IReadOnlyDictionary<string, object?> metadata)`
- `Result.Failure(Exception? ex)` – derives the message from the exception and stores the exception under `"Exception"` in the resulting error.
- `Result.Failure(string message, Exception? ex)`
- `Result.Failure(IError error)`
- `Result.Failure(IEnumerable<IError> errors)`
- `Result.Failure(IReadOnlyList<IError> errors)`

Static factory methods returning `Result<TValue>`:
- `Result.Success<TValue>(TValue value)`
- `Result.Failure<TValue>()`
- `Result.Failure<TValue>(string message)`
- `Result.Failure<TValue>(string message, (string Key, object? Value) metadata)`
- `Result.Failure<TValue>(string message, KeyValuePair<string, object?> metadata)`
- `Result.Failure<TValue>(string message, IReadOnlyDictionary<string, object?> metadata)`
- `Result.Failure<TValue>(Exception? ex)` – derives the message from the exception and stores the exception under `"Exception"` in the resulting error.
- `Result.Failure<TValue>(string message, Exception? ex)`
- `Result.Failure<TValue>(IError error)`
- `Result.Failure<TValue>(IEnumerable<IError> errors)`
- `Result.Failure<TValue>(IReadOnlyList<IError> errors)`

Instance members:
- `bool IsSuccess()`
- `bool IsFailure()`
- `bool IsFailure(out IError error)` – retrieves the first error.
- `bool HasError<TError>()` / `bool HasError<TError>(out TError error)` – `TError : IError`
- `Result AsFailure()` – ensure a failed result preserving existing errors.
- `Result<TDestination> AsFailure<TDestination>()` – convert to a different failure type.
- `IReadOnlyCollection<IError> Errors`
- Implicit conversion from `Error` to `Result`.
- Equality: implements `IEquatable<Result>` with `Equals(in Result)` and `Equals(object?)`, provides `GetHashCode()`, and `==`/`!=` operators. Overrides `ToString()`.
- Implements `IResult` and `IActionableResult<Result>`.


### `Result<TValue>` (readonly struct)
Represents a result carrying a value on success.
Constructors are internal. Create instances using the static `Result` methods or via the implicit conversions from `TValue` and `Error`.

Instance members:
- `bool IsSuccess()`
- `bool IsSuccess(out TValue value)`
- `bool IsSuccess(out TValue value, out IError error)`
- `bool IsFailure()`
- `bool IsFailure(out IError error)`
- `bool IsFailure(out IError error, out TValue value)`
- `bool HasError<TError>()` / `bool HasError<TError>(out TError error)` – `TError : IError`
- `Result AsFailure()` – ensure a failed result preserving existing errors.
- `Result<TDestination> AsFailure<TDestination>()`
- `IReadOnlyCollection<IError> Errors`
- Implicit conversions: `TValue` → success result, `Error` → failure result.
- Equality: implements `IEquatable<Result<TValue>>` with `Equals(in Result<TValue>)` and `Equals(object?)`, provides `GetHashCode()`, and `==`/`!=` operators. Overrides `ToString()`.
- Implements `IResult<TValue>` and `IActionableResult<TValue, Result<TValue>>`.


### `Error` (class)
Represents an error with an optional message and metadata.
This class is not sealed, enabling custom error subclasses.

Constructors:
- `Error()` – empty error.
- `Error(string message)`
- `Error(Exception? ex)` – derives the message from the exception and stores it under `"Exception"` in `Metadata`.
- `Error(string message, Exception? ex)` – when `ex` is not null, stores the exception under `"Exception"` in `Metadata`.
- `Error(string message, KeyValuePair<string, object?> metadata)`
- `Error(string message, IEnumerable<KeyValuePair<string, object?>> metadata)`
- `Error(string message, IReadOnlyDictionary<string, object?> metadata)`

Properties:
- `string Message`
- `IReadOnlyDictionary<string, object?> Metadata`
- `Exception? Exception` – retrieved from the `Metadata` entry named "Exception" if present
- `static IError Empty`

Properties are init-only to keep errors immutable, and `Error.Empty` exposes an empty instance for reuse.
Implements `IEquatable<Error>` with equality operators, `Equals(...)`, `GetHashCode()`, and overrides `ToString()`.

### Interfaces

#### `IError`
- `string Message { get; }`
- `Exception? Exception { get; }`
- `IReadOnlyDictionary<string, object?> Metadata { get; }`

#### `IResult`
- `IReadOnlyCollection<IError> Errors`
- `bool IsSuccess()`
- `bool IsFailure()`
- `bool IsFailure(out IError error)`
- `bool HasError<TError>()` – `TError : IError`
- `bool HasError<TError>(out TError error)` – `TError : IError`

#### `IResult<TValue>` – extends `IResult`
- `bool IsSuccess(out TValue value)`
- `bool IsSuccess(out TValue value, out IError error)`
- `bool IsFailure(out IError error, out TValue value)`

#### `IActionableResult<TResult>`
- extends `IResult`
- generic constraint: `where TResult : IResult`
- `static abstract TResult Success()`
- `static abstract TResult Failure()`
- `static abstract TResult Failure(string errorMessage)`
- `static abstract TResult Failure(string errorMessage, (string Key, object? Value) metadata)`
- `static abstract TResult Failure(string errorMessage, KeyValuePair<string, object?> metadata)`
- `static abstract TResult Failure(string errorMessage, IReadOnlyDictionary<string, object?> metadata)`
- `static abstract TResult Failure(Exception? ex)`
- `static abstract TResult Failure(string errorMessage, Exception? ex)`
- `static abstract TResult Failure(IError error)`
- `static abstract TResult Failure(IEnumerable<IError> errors)`
- `static abstract TResult Failure(IReadOnlyList<IError> errors)`

#### `IActionableResult<TValue, TResult>`
- extends `IResult<TValue>`
- generic constraint: `where TResult : IResult<TValue>`
- `static abstract TResult Success(TValue value)`
- `static abstract TResult Failure()`
- `static abstract TResult Failure(string errorMessage)`
- `static abstract TResult Failure(string errorMessage, (string Key, object? Value) metadata)`
- `static abstract TResult Failure(string errorMessage, KeyValuePair<string, object?> metadata)`
- `static abstract TResult Failure(string errorMessage, IReadOnlyDictionary<string, object?> metadata)`
- `static abstract TResult Failure(Exception? ex)`
- `static abstract TResult Failure(string errorMessage, Exception? ex)`
- `static abstract TResult Failure(IError error)`
- `static abstract TResult Failure(IEnumerable<IError> errors)`
- `static abstract TResult Failure(IReadOnlyList<IError> errors)`
## Pattern matching on .NET 11

`Result.AsUnion()` returns a `ResultUnion` view with `Succeeded` and `Failed` cases.
`Result<TValue>.AsUnion()` returns a `ResultUnion<TValue>` view with `Succeeded<TValue>(TValue Value)` and `Failed` cases.
The `Failed.Failure` property exposes the non-generic failure with its original error collection.
Typed patterns use the union's `TryGetValue` overloads. Reading the object-valued `Value` property boxes the case.
The default view represents failure, and a successful null value is a successful case.

## Usage Pattern
1. Create results using the static `Result` methods rather than constructors.
2. Check results with `IsSuccess()`/`IsFailure()` before accessing values or errors.
3. Use `HasError<TError>()` to branch on specific error types.
4. Custom errors can inherit from `Error` to represent domain-specific failures.
5. Convert failed results to another type with `AsFailure()` or `AsFailure<TDestination>()`.
6. Prefer returning `Result` or `Result<TValue>` from methods instead of throwing exceptions.

## Target Frameworks
This library targets `net8.0`, `net9.0`, `net10.0`, and `net11.0` and is AOT-compatible.
