# Getting Started

LightResults centers on three primary types `Result`, `Result<TValue>`, and `Error`.

- The `Result` struct represents a generic result indicating success or failure.
- The `Result<TValue>` struct represents a success or failure result with a value.
- The `Error` class represents an error with a message, optional metadata, and an optional exception.

### Creating a successful result

Successful results can be created using the `Success` method.

```csharp
var successResult = Result.Success();

var successResultWithValue = Result.Success(349.4);
```

### Creating a failure result

Failed results can be created using the `Failure` method.

```csharp
var failureResult = Result.Failure();

var failureResultWithMessage = Result.Failure("Operation failure!");

var failureResultWithMessageAndMetadata = Result.Failure("Operation failure!", ("UserId", userId));

var failureResultWithMessageAndException = Result.Failure("Operation failure!", ex);
```

### Creating failures from spans and collection expressions

The span overloads accept error sequences or metadata entries and snapshot their contents. Collection expressions can use these overloads without creating a temporary input collection:

```csharp
var validationResult = Result.Failure([
    new Error("Name is required."),
    new Error("Email is required.")
]);

var failedValue = Result.Failure<int>([
    new Error("The value is invalid.")
]);

var failureWithMetadata = Result.Failure("Validation failed.", [
    new KeyValuePair<string, object?>("Field", "Email"),
    new KeyValuePair<string, object?>("Code", "Required")
]);
```

Existing buffers can be passed as `ReadOnlySpan<IError>` or `ReadOnlySpan<KeyValuePair<string, object?>>`. Error constructors accept metadata spans as well. Entries are copied into owned storage; referenced error instances and metadata values are not cloned.

### Checking the state of a result

There are two methods used to check a result, `IsSuccess()` and `IsFailure()`. Both of which have several overloads to obtain the
value and error.

```csharp
if (result.IsSuccess())
{
    // The result is successful.
}

if (result.IsFailure(out var error))
{
    // The result is failure.
    if (error.Message.Length > 0)
        Console.WriteLine(error.Message);
    else
        Console.WriteLine("An unknown error occurred!");
}
```

Use `IsFailure()` to check the result state. A failure constructed from an empty collection has zero entries
in `Errors`, and `IsFailure(out var error)` returns `Error.Empty` for it. Individual errors and collection entries
must be non-null. Metadata keys must also be non-null.

### Getting the value

The value from a successful result can be retrieved through the `out` parameter of the `IsSuccess()` method.

```csharp
if (result.IsSuccess(out var value))
{
    Console.WriteLine($"Value is {value}");
}
```

### Exhaustive matching with C# 15

When targeting .NET 11, import `LightResults.PatternMatching` and call `AsUnion()` to switch on a result.
The method returns `ResultUnion` for `Result` and `ResultUnion<TValue>` for `Result<TValue>`.
The compiler warns if a switch expression leaves out either case.

```csharp
using LightResults;
using LightResults.PatternMatching;

var result = Result.Success(42);
var message = result.AsUnion() switch
{
    Succeeded<int>(var value) => $"Received {value}",
    Failed failed => $"Errors: {failed.Failure.Errors.Count}",
};
```

For a result without a value, match `Succeeded` and `Failed`. The view always has a case.
A default result matches `Failed`, while `Result.Success<string?>(null)` matches `Succeeded<string?>`.
The failed case preserves the full error collection, including an explicitly empty collection.
Use typed patterns to avoid boxing. Reading the union's `Value` property boxes the case.

### Combining results with domain unions

A native union can describe a successful business decision. A failed result can still carry an operational error,
such as a connection failure. Give `Success` the union type explicitly so the compiler infers the intended return type.

```csharp
using LightResults;

public sealed record Approved(string AuthorizationCode);
public sealed record Declined(string Reason);
public union PaymentDecision(Approved, Declined);

public static class Payments
{
    public static Result<PaymentDecision> Approve(string code) =>
        Result.Success<PaymentDecision>(new Approved(code));

    public static Result<PaymentDecision> Decline(string reason) =>
        Result.Success<PaymentDecision>(new Declined(reason));
}
```

### Converting failed results

Use `AsFailure` to propagate a failure to another result type. It reuses the original error collection.
Calling it on a success creates a failure, so check the state first.

```csharp
var result = Result.Failure("Invalid input");
var typed = result.AsFailure<int>();
var backToNonGeneric = typed.AsFailure();
```


### Creating errors

Errors can be created with or without a message.

```csharp
var errorWithoutMessage = new Error();

var errorWithMessage = new Error("Something went wrong!");
```

Or with a message and metadata.

```csharp
var errorWithMetadataTuple = new Error("Something went wrong!", ("Key", "Value"));

var metadata = new Dictionary<string, object> { { "Key", "Value" } };
var errorWithMetadataDictionary = new Error("Something went wrong!", metadata);

var errorWithMetadataKeyValuePair = new Error("Something went wrong!", new KeyValuePair<string, object>("Key", "Value"));

var errorWithMetadataEnumerable = new Error("Something went wrong!", new[] { new KeyValuePair<string, object>("Key", "Value") });

var ex = new InvalidOperationException();
var errorWithException = new Error(ex);

var errorWithMessageAndException = new Error("Something went wrong!", ex);
```

### Accessing the Exception property

When an error contains an exception, it can be accessed through the `Exception` property available on both `Error` and `IError`.

```csharp
var ex = new InvalidOperationException("Something went wrong!");
var error = new Error(ex);

if (error.Exception != null)
{
    Console.WriteLine($"Exception: {error.Exception.Message}");
}

// Also works with IError interface
IError interfaceError = error;
if (interfaceError.Exception != null)
{
    Console.WriteLine($"Exception: {interfaceError.Exception.Message}");
}
```

### Custom errors

The best way to represent specific errors is to make custom error classes that inherit from `Error`
and define the error message as a base constructor parameter.

```csharp
var notFoundError = new NotFoundError();
var notFoundResult = Result.Failure(notFoundError);

public sealed class NotFoundError : Error
{
    public NotFoundError()
        : base("The resource cannot be found.")
    {
    }
}
```

Then the result can be checked against that error type.

```csharp
if (result.IsFailure(out var error) && error is NotFoundError)
{
    // Looks like the resource was not found, we better do something about that!
}
```

Or checked to see if there are any errors of that type.

```csharp
if (result.IsFailure() && result.HasError<NotFoundError>())
{
    // At least one of the errors was a NotFoundError.
}
```

This can be especially useful when combined with metadata that is related to a specific type of error.

```csharp
public sealed class HttpError : Error
{
    public HttpError(HttpStatusCode statusCode)
        : base("An HTTP error occurred.", ("StatusCode", statusCode))
    {
    }
}
```

We can further simplify creating errors by creating an error factory.

```csharp
public static class AppError
{
    public static Result NotFound()
    {
        var notFoundError = new NotFoundError();
        return Result.Failure(notFoundError);
    }

    public static Result HttpError(HttpStatusCode statusCode)
    {
        var httpError = new HttpError(statusCode);
        return Result.Failure(httpError);
    }
}
```

Which clearly and explicitly describes the results.

```csharp
public Result GetPerson(int id)
{
    var person = _database.GetPerson(id);

    if (person is null)
        return AppError.NotFound();

    return Result.Success();
}
```

### Matching a closed error family with C# 15

Keep application-specific errors in a closed hierarchy derived from `Error`. `HasError<TError>` finds the first
matching error anywhere in the collection. Once the type is known, the compiler can check every case in that family.

```csharp
using LightResults;

public closed class OrderError(string message) : Error(message) { }
public sealed class OutOfStock() : OrderError("Out of stock.") { }
public sealed class InvalidQuantity() : OrderError("Invalid quantity.") { }

public static class Orders
{
    public static string Describe(Result result)
    {
        if (result.HasError<OrderError>(out var error))
        {
            return error switch
            {
                OutOfStock => "Offer a backorder.",
                InvalidQuantity => "Ask for a new quantity.",
            };
        }

        return result.IsSuccess() ? "Order accepted." : "Order failed.";
    }
}
```

### Handling Exceptions

Specific overloads have been added to `Failure()` and `Failure<TValue>()` to simplify using try-catch blocks and return from them with a result instead of throwing.

```csharp
public Result DoSomeWork()
{
    try
    {
        // We must not throw an exception in this method!
    }
    catch(Exception ex)
    {
        return Result.Failure(ex);
    }

    return Result.Success();
}
```

### Static abstract members in interfaces

Use `IActionableResult` from `LightResults.Common` to call static factories on a generic result type.
The two constraints below support results without and with a value, respectively.

```csharp
using LightResults;
using LightResults.Common;

public static class AppError
{
    public static TResult NotFound<TResult>()
        where TResult : IActionableResult<TResult>
    {
        var error = new NotFoundError();
        return TResult.Failure(error);
    }

    public static TResult NotFound<TValue, TResult>()
        where TResult : IActionableResult<TValue, TResult>
    {
        var error = new NotFoundError();
        return TResult.Failure(error);
    }
}
```

With the `NotFoundError` defined above, call `AppError.NotFound<Result>()` or `AppError.NotFound<int, Result<int>>()`.
