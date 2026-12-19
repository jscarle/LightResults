#if NET11_0_OR_GREATER
using LightResults.PatternMatching;
using Shouldly;

namespace LightResults.Tests;

public sealed class ResultUnionTests
{
    [Fact]
    public void AsUnion_WithSuccess_ShouldMatchSucceeded()
    {
        // Arrange
        var result = Result.Success();

        // Act
        var union = result.AsUnion();
        var succeeded = union switch
        {
            Succeeded => true,
            Failed => false,
        };

        // Assert
        succeeded.ShouldBeTrue();
        union.HasValue.ShouldBeTrue();
        union.TryGetValue(out Succeeded _).ShouldBeTrue();
        union.TryGetValue(out Failed _).ShouldBeFalse();
        union.Value.ShouldBeOfType<Succeeded>();
    }

    [Fact]
    public void AsUnion_WithValue_ShouldMatchSucceededAndExposeValue()
    {
        // Arrange
        var result = Result.Success(42);

        // Act
        var union = result.AsUnion();
        var matchedValue = union switch
        {
            Succeeded<int>(var value) => value,
            Failed => -1,
        };

        // Assert
        matchedValue.ShouldBe(42);
        union.HasValue.ShouldBeTrue();
        union.TryGetValue(out Succeeded<int> success).ShouldBeTrue();
        success.Value.ShouldBe(42);
        union.TryGetValue(out Failed _).ShouldBeFalse();
        union.Value.ShouldBeOfType<Succeeded<int>>().Value.ShouldBe(42);
    }

    [Fact]
    public void AsUnion_WithNullSuccess_ShouldPreserveNullInsideSucceeded()
    {
        // Arrange
        var result = Result.Success<string?>(null);

        // Act
        var union = result.AsUnion();

        // Assert
        union.HasValue.ShouldBeTrue();
        union.TryGetValue(out Succeeded<string?> success).ShouldBeTrue();
        success.Value.ShouldBeNull();
        union.TryGetValue(out Failed _).ShouldBeFalse();
        union.Value.ShouldBeOfType<Succeeded<string?>>().Value.ShouldBeNull();
    }

    [Fact]
    public void AsUnion_WithErrorAsValue_ShouldDistinguishSuccessFromFailure()
    {
        // Arrange
        IError error = new Error("Validation failed.");

        // Act
        var success = Result.Success(error).AsUnion();
        var failure = Result.Failure<IError>(error).AsUnion();

        // Assert
        success.TryGetValue(out Succeeded<IError> succeeded).ShouldBeTrue();
        succeeded.Value.ShouldBeSameAs(error);
        success.TryGetValue(out Failed _).ShouldBeFalse();
        failure.TryGetValue(out Succeeded<IError> _).ShouldBeFalse();
        failure.TryGetValue(out Failed failed).ShouldBeTrue();
        failed.Failure.Errors.ShouldHaveSingleItem().ShouldBeSameAs(error);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void AsUnion_WithFailure_ShouldPreserveErrorCollection(int count)
    {
        // Arrange
        var errors = new IError[count];
        for (var index = 0; index < count; index++)
            errors[index] = new Error($"Error {index}");
        var result = Result.Failure(errors.AsSpan());
        var valueResult = Result.Failure<int>(errors.AsSpan());

        // Act
        var union = result.AsUnion();
        var valueUnion = valueResult.AsUnion();

        // Assert
        union.HasValue.ShouldBeTrue();
        union.TryGetValue(out Succeeded _).ShouldBeFalse();
        union.TryGetValue(out Failed failed).ShouldBeTrue();
        failed.Failure.IsFailure().ShouldBeTrue();
        failed.Failure.Errors.ShouldBeSameAs(result.Errors);
        union.Value.ShouldBeOfType<Failed>().Failure.Errors.ShouldBeSameAs(result.Errors);
        valueUnion.HasValue.ShouldBeTrue();
        valueUnion.TryGetValue(out Succeeded<int> _).ShouldBeFalse();
        valueUnion.TryGetValue(out Failed valueFailed).ShouldBeTrue();
        valueFailed.Failure.IsFailure().ShouldBeTrue();
        valueFailed.Failure.Errors.ShouldBeSameAs(valueResult.Errors);
        valueUnion.Value.ShouldBeOfType<Failed>().Failure.Errors.ShouldBeSameAs(valueResult.Errors);
    }

    [Fact]
    public void AsUnion_WithDefaultResults_ShouldMatchFailedWithEmptyError()
    {
        // Arrange
        Result result = default;
        Result<int> valueResult = default;

        // Act
        var failure = result.AsUnion() switch
        {
            Succeeded => Result.Success(),
            Failed failed => failed.Failure,
        };
        var valueFailure = valueResult.AsUnion() switch
        {
            Succeeded<int> => Result.Success(),
            Failed failed => failed.Failure,
        };

        // Assert
        failure.IsFailure().ShouldBeTrue();
        failure.Errors.ShouldHaveSingleItem().ShouldBeSameAs(Error.Empty);
        valueFailure.IsFailure().ShouldBeTrue();
        valueFailure.Errors.ShouldHaveSingleItem().ShouldBeSameAs(Error.Empty);
    }

    [Fact]
    public void DefaultUnion_ShouldContainFailedWithEmptyError()
    {
        // Arrange
        ResultUnion union = default;
        ResultUnion<int> valueUnion = default;

        // Act & Assert
        union.HasValue.ShouldBeTrue();
        union.TryGetValue(out Failed failed).ShouldBeTrue();
        failed.Failure.Errors.ShouldHaveSingleItem().ShouldBeSameAs(Error.Empty);
        union.Value.ShouldBeOfType<Failed>();
        valueUnion.HasValue.ShouldBeTrue();
        valueUnion.TryGetValue(out Failed valueFailed).ShouldBeTrue();
        valueFailed.Failure.Errors.ShouldHaveSingleItem().ShouldBeSameAs(Error.Empty);
        valueUnion.Value.ShouldBeOfType<Failed>();
    }

    [Fact]
    public void ImplicitConversion_FromSucceeded_ShouldPreserveSuccessAndValue()
    {
        // Act
        ResultUnion union = new Succeeded();
        ResultUnion<int> valueUnion = new Succeeded<int>(42);

        // Assert
        union.TryGetValue(out Succeeded _).ShouldBeTrue();
        valueUnion.TryGetValue(out Succeeded<int> success).ShouldBeTrue();
        success.Value.ShouldBe(42);
    }

    [Fact]
    public void ImplicitConversion_FromFailed_ShouldPreserveErrorCollection()
    {
        // Arrange
        var result = Result.Failure("Validation failed.");
        result.AsUnion().TryGetValue(out Failed failure).ShouldBeTrue();

        // Act
        ResultUnion union = failure;
        ResultUnion<int> valueUnion = failure;

        // Assert
        union.TryGetValue(out Failed failed).ShouldBeTrue();
        failed.Failure.Errors.ShouldBeSameAs(result.Errors);
        valueUnion.TryGetValue(out Failed valueFailed).ShouldBeTrue();
        valueFailed.Failure.Errors.ShouldBeSameAs(result.Errors);
    }
}
#endif
