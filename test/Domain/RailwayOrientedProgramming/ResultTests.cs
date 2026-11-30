
using SharedKernel.Domain.RailwayOrientedProgramming;

namespace SharedKernel.Domain.Tests.RailwayOrientedProgramming;

public class ResultTests
{
    #region Creation

    [Fact]
    public void NullableResultIsSuccess()
    {
        string? text = null;

        var result = string.IsNullOrWhiteSpace(text)
            ? Result.Empty<string>()
            : Result<string>.Create(text);

        result.IsSuccess.Should().BeTrue();
        result.HasValue.Should().BeTrue();
        result.Value.Should().BeNull();
    }

    [Fact]
    public void NullableResultIsSuccess2()
    {
        CreateNull().IsSuccess.Should().BeTrue();
    }

    [Fact]
    public void DefaultResultIsFailure()
    {
        var result = default(Result<string>);

        result.IsSuccess.Should().BeFalse();
        result.IsFailure.Should().BeTrue();
        result.HasValue.Should().BeFalse();
    }

    [Fact]
    public void ResultWithValueIsSuccess()
    {
        var result = Result<string>.Create("value");

        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Value.Should().Be("value");
        result.Messages.Should().BeEmpty();
    }

    [Fact]
    public void ResultWithWarningIsSuccess()
    {
        var warning = Warning.Create("Warning");

        var result = Result<string>.Create("value", [warning]);

        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Messages.Should().ContainSingle();
    }

    [Fact]
    public void ResultWithErrorIsFailure()
    {
        var error = Error.Create("Error");

        var result = Result<string>.Create([error]);

        result.IsSuccess.Should().BeFalse();
        result.IsFailure.Should().BeTrue();
        result.HasValue.Should().BeFalse();
    }

    [Fact]
    public void ResultWithoutMessagesIsSuccess()
    {
        var result = Result<string>.Create("value");

        result.Messages.Should().BeEmpty();
    }

    [Fact]
    public void ImplicitConversionIsSuccess()
    {
        Result<string> result = "value";

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("value");
    }

    #endregion

    #region Value

    [Fact]
    public void AccessValueOfFailureThrowsException()
    {
        var result = Result<string>.Create(
            [Error.Create("Error")]);

        var action = () => _ = result.Value;

        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void AccessValueOfDefaultThrowsException()
    {
        var result = default(Result<string>);

        var action = () => _ = result.Value;

        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void EmptyResultCanContainNullValue()
    {
        var result = Result.Empty<string>();

        result.IsSuccess.Should().BeTrue();
        result.HasValue.Should().BeTrue();
        result.Value.Should().BeNull();
    }

    #endregion

    #region Map

    [Fact]
    public void MapTransformsValue()
    {
        var result = Result<int>.Create(10)
            .Map(x => x.ToString());

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("10");
    }

    [Fact]
    public void MapDoesNotExecuteWhenFailure()
    {
        var executed = false;

        var result = Result<int>.Create(
            [Error.Create("Error")]);

        var mapped = result.Map(x =>
        {
            executed = true;
            return x.ToString();
        });

        mapped.IsFailure.Should().BeTrue();
        executed.Should().BeFalse();
    }

    [Fact]
    public void MapPreservesWarnings()
    {
        var warning = Warning.Create("Warning");

        var result = Result<int>.Create(10, [warning])
            .Map(x => x.ToString());

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("10");
        result.Messages.Should().ContainSingle()
            .Which.Should().Be(warning);
    }

    #endregion

    #region Bind

    [Fact]
    public void BindExecutesNextOperation()
    {
        var result = Result<int>.Create(10)
            .Bind(x => Result<string>.Create(x.ToString()));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("10");
    }

    [Fact]
    public void BindDoesNotExecuteWhenFailure()
    {
        var executed = false;

        var result = Result<int>.Create(
            [Error.Create("Error")]);

        var bound = result.Bind(x =>
        {
            executed = true;
            return Result<string>.Create(x.ToString());
        });

        bound.IsFailure.Should().BeTrue();
        executed.Should().BeFalse();
    }

    [Fact]
    public void BindPreservesPreviousWarnings()
    {
        var warning = Warning.Create("Warning");

        var result = Result<int>.Create(10, [warning])
            .Bind(x => Result<string>.Create(x.ToString()));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("10");
        result.Messages.Should().ContainSingle()
            .Which.Should().Be(warning);
    }

    [Fact]
    public void BindCombinesWarnings()
    {
        var warning1 = Warning.Create("Warning 1");
        var warning2 = Warning.Create("Warning 2");

        var result = Result<int>.Create(10, [warning1])
            .Bind(x => Result<string>.Create(
                x.ToString(), [warning2]));

        result.IsSuccess.Should().BeTrue();
        result.Messages.Should().HaveCount(2);
    }

    [Fact]
    public void BindPropagatesFailure()
    {
        var result = Result<int>.Create(10)
            .Bind(_ => Result<string>.Create(
                [Error.Create("Error")]));

        result.IsFailure.Should().BeTrue();
    }

    #endregion

    #region Tap

    [Fact]
    public void TapExecutesAction()
    {
        var executed = false;

        var result = Result<int>.Create(10)
            .Tap(x => executed = x == 10);

        result.IsSuccess.Should().BeTrue();
        executed.Should().BeTrue();
    }

    [Fact]
    public void TapDoesNotExecuteWhenFailure()
    {
        var executed = false;

        var result = Result<int>.Create(
            [Error.Create("Error")]);

        var tapped = result.Tap(_ => executed = true);

        tapped.IsFailure.Should().BeTrue();
        executed.Should().BeFalse();
    }

    [Fact]
    public void TapPreservesWarnings()
    {
        var warning = Warning.Create("Warning");

        var result = Result<int>.Create(10, [warning])
            .Tap(_ => { });

        result.IsSuccess.Should().BeTrue();
        result.Messages.Should().ContainSingle();
    }

    #endregion

    #region Ensure

    [Fact]
    public void EnsureReturnsSuccessWhenPredicateIsTrue()
    {
        var result = Result<int>.Create(10)
            .Ensure(
                x => x > 0,
                () => Error.Create("Invalid value"));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(10);
    }

    [Fact]
    public void EnsureReturnsFailureWhenPredicateIsFalse()
    {
        var result = Result<int>.Create(0)
            .Ensure(
                x => x > 0,
                () => Error.Create("Invalid value"));

        result.IsFailure.Should().BeTrue();
    }

    [Fact]
    public void EnsureDoesNotExecutePredicateWhenFailure()
    {
        var executed = false;

        var result = Result<int>.Create(
            [Error.Create("Previous error")]);

        var ensured = result.Ensure(
            _ =>
            {
                executed = true;
                return true;
            },
            () => Error.Create("New error"));

        ensured.IsFailure.Should().BeTrue();
        executed.Should().BeFalse();
    }

    [Fact]
    public void EnsurePreservesWarnings()
    {
        var warning = Warning.Create("Warning");

        var result = Result<int>.Create(10, [warning])
            .Ensure(
                x => x > 0,
                () => Error.Create("Invalid value"));

        result.IsSuccess.Should().BeTrue();
        result.Messages.Should().ContainSingle();
    }

    [Fact]
    public void EnsurePreservesWarningsWhenPredicateFails()
    {
        var warning = Warning.Create("Warning");

        var result = Result<int>.Create(0, [warning])
            .Ensure(
                x => x > 0,
                () => Error.Create("Invalid value"));

        result.IsFailure.Should().BeTrue();
        result.Messages.Should().HaveCount(2);
    }

    #endregion

    #region ToString

    [Fact]
    public void ToStringReturnsValueWhenSuccess()
    {
        var result = Result<int>.Create(10);

        result.ToString().Should().Be("10");
    }

    [Fact]
    public void ToStringReturnsMessagesWhenFailure()
    {
        var result = Result<int>.Create(
            [Error.Create("Error")]);

        result.ToString().Should().Contain("Error");
    }

    [Fact]
    public void ToStringDoesNotThrowWhenDefault()
    {
        var result = default(Result<int>);

        var action = result.ToString;

        action.Should().NotThrow();
    }

    #endregion

    private static Result<string?> CreateNull() => null;
}
