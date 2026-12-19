using System.Collections.ObjectModel;
using Shouldly;

namespace LightResults.Tests;

public sealed class ResultErrorTests
{
    [Fact]
    public void AsFailure_WithSingleError_ShouldReuseSnapshotAcrossResultTypes()
    {
        // Arrange
        var error = new Error("Not found.");
        var result = Result.Failure(error);

        // Act
        var typed = result.AsFailure<int>();
        var converted = typed.AsFailure<string>();
        var untyped = converted.AsFailure();

        // Assert
        typed.Errors.ShouldBeSameAs(result.Errors);
        converted.Errors.ShouldBeSameAs(result.Errors);
        untyped.Errors.ShouldBeSameAs(result.Errors);
        untyped.IsFailure(out var original).ShouldBeTrue();
        original.ShouldBeSameAs(error);
    }

    [Fact]
    public void Failure_WithNullError_ShouldRejectError()
    {
        // Arrange
        IError error = null!;

        // Act & Assert
        Should.Throw<ArgumentNullException>(() => Result.Failure(error));
        Should.Throw<ArgumentNullException>(() => Result.Failure<int>(error));
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(3, 0)]
    [InlineData(3, 1)]
    [InlineData(3, 2)]
    public void Failure_WithNullErrorInCollection_ShouldRejectCollection(int count, int nullIndex)
    {
        // Arrange
        var errors = new IError[count];
        for (var index = 0; index < count; index++)
        {
            if (index != nullIndex)
                errors[index] = new Error($"Error {index}");
        }

        var list = new List<IError>(errors);
        var collection = new LinkedList<IError>(errors);
        var readOnlyCollection = new Queue<IError>(errors);
        var enumerable = Enumerable.Range(0, count).Select(index => errors[index]);

        // Act & Assert
        Should.Throw<ArgumentException>(() => Result.Failure(errors.AsSpan()));
        Should.Throw<ArgumentException>(() => Result.Failure<int>(errors.AsSpan()));
        Should.Throw<ArgumentException>(() => Result.Failure(list));
        Should.Throw<ArgumentException>(() => Result.Failure<int>(list));
        Should.Throw<ArgumentException>(() => Result.Failure(collection));
        Should.Throw<ArgumentException>(() => Result.Failure<int>(collection));
        Should.Throw<ArgumentException>(() => Result.Failure(readOnlyCollection));
        Should.Throw<ArgumentException>(() => Result.Failure<int>(readOnlyCollection));
        Should.Throw<ArgumentException>(() => Result.Failure(enumerable));
        Should.Throw<ArgumentException>(() => Result.Failure<int>(enumerable));
    }

    [Fact]
    public void HasError_WithDefaultResult_ShouldFindEmptyErrorByInterface()
    {
        // Arrange
        Result result = default;
        Result<int> valueResult = default;

        // Act & Assert
        result.HasError<IError>().ShouldBeTrue();
        result.HasError<IError>(out var error).ShouldBeTrue();
        error.ShouldBeSameAs(Error.Empty);
        valueResult.HasError<IError>().ShouldBeTrue();
        valueResult.HasError<IError>(out var valueError).ShouldBeTrue();
        valueError.ShouldBeSameAs(Error.Empty);
    }

    [Fact]
    public void HasError_WithEmptyErrorCollection_ShouldPreserveFallbackOnlyForError()
    {
        // Arrange
        var result = Result.Failure(ReadOnlySpan<IError>.Empty);
        var valueResult = Result.Failure<int>(ReadOnlySpan<IError>.Empty);

        // Act & Assert
        result.Errors.ShouldBeEmpty();
        result.HasError<Error>().ShouldBeTrue();
        result.HasError<Error>(out var error).ShouldBeTrue();
        error.ShouldBeSameAs(Error.Empty);
        result.HasError<IError>().ShouldBeFalse();
        result.HasError<IError>(out var interfaceError).ShouldBeFalse();
        interfaceError.ShouldBeNull();

        valueResult.Errors.ShouldBeEmpty();
        valueResult.HasError<Error>().ShouldBeTrue();
        valueResult.HasError<Error>(out var valueError).ShouldBeTrue();
        valueError.ShouldBeSameAs(Error.Empty);
        valueResult.HasError<IError>().ShouldBeFalse();
        valueResult.HasError<IError>(out var valueInterfaceError).ShouldBeFalse();
        valueInterfaceError.ShouldBeNull();
    }

    [Fact]
    public void HasError_WithIndependentErrorOnly_ShouldNotMatchErrorClass()
    {
        // Arrange
        var independentError = new IndependentError();
        var result = Result.Failure(independentError);
        var valueResult = Result.Failure<int>(independentError);

        // Act & Assert
        result.HasError<Error>().ShouldBeFalse();
        result.HasError<Error>(out var error).ShouldBeFalse();
        error.ShouldBeNull();
        result.HasError<IError>(out var interfaceError).ShouldBeTrue();
        interfaceError.ShouldBeSameAs(independentError);

        valueResult.HasError<Error>().ShouldBeFalse();
        valueResult.HasError<Error>(out var valueError).ShouldBeFalse();
        valueError.ShouldBeNull();
        valueResult.HasError<IError>(out var valueInterfaceError).ShouldBeTrue();
        valueInterfaceError.ShouldBeSameAs(independentError);
    }

    [Fact]
    public void HasError_WithMixedErrorTypes_ShouldReturnFirstMatchingError()
    {
        // Arrange
        var independentError = new IndependentError();
        var firstMatch = new Error("First match");
        IReadOnlyList<IError> errors = [independentError, firstMatch, new Error("Second match")];
        var result = Result.Failure(errors);
        var valueResult = Result.Failure<int>(errors);

        // Act & Assert
        result.HasError<Error>().ShouldBeTrue();
        result.HasError<Error>(out var error).ShouldBeTrue();
        error.ShouldBeSameAs(firstMatch);
        result.HasError<IError>(out var interfaceError).ShouldBeTrue();
        interfaceError.ShouldBeSameAs(independentError);

        valueResult.HasError<Error>().ShouldBeTrue();
        valueResult.HasError<Error>(out var valueError).ShouldBeTrue();
        valueError.ShouldBeSameAs(firstMatch);
        valueResult.HasError<IError>(out var valueInterfaceError).ShouldBeTrue();
        valueInterfaceError.ShouldBeSameAs(independentError);
    }

    private sealed class IndependentError : IError
    {
        public string Message => "Independent error";
        public Exception? Exception => null;
        public IReadOnlyDictionary<string, object?> Metadata => ReadOnlyDictionary<string, object?>.Empty;
    }
}
