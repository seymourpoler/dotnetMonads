using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace Monad.Either.Unit.Test;

public class EitherExtensionsShould
{
    [Fact]
    public async Task Wrap_a_synchronous_right_either_in_a_task()
    {
        var source = Either<string, int>.Right(42);

        var result = await source.ToAsync();

        result.Match(
            onRight: value => { value.ShouldBe(42); return true; },
            onLeft: _ => false).ShouldBeTrue();
    }

    [Fact]
    public async Task Wrap_a_synchronous_left_either_in_a_task()
    {
        var source = Either<string, int>.Left("error");

        var result = await source.ToAsync();

        result.Match(
            onRight: _ => false,
            onLeft: left => { left.ShouldBe("error"); return true; }).ShouldBeTrue();
    }

    [Fact]
    public async Task Return_the_same_task_when_calling_ToAsync_on_an_async_either()
    {
        var source = Task.FromResult(Either<string, int>.Right(42));

        var result = source.ToAsync();

        result.ShouldBeSameAs(source);
        (await result).Match(
            onRight: value => { value.ShouldBe(42); return true; },
            onLeft: _ => false).ShouldBeTrue();
    }

    [Fact]
    public async Task Select_projects_the_right_value()
    {
        var source = Task.FromResult(Either<string, int>.Right(2));

        var result = await source.Select(value => value * 10);

        result.Match(
            onRight: value => { value.ShouldBe(20); return true; },
            onLeft: _ => false).ShouldBeTrue();
    }

    [Fact]
    public async Task Select_returns_the_left_value_without_invoking_the_selector()
    {
        var wasExecuted = false;
        var source = Task.FromResult(Either<string, int>.Left("error"));

        var result = await source.Select(value =>
        {
            wasExecuted = true;
            return value * 10;
        });

        wasExecuted.ShouldBeFalse();
        result.Match(
            onRight: _ => false,
            onLeft: left => { left.ShouldBe("error"); return true; }).ShouldBeTrue();
    }

    [Fact]
    public async Task SelectMany_with_async_bind_projects_the_right_values()
    {
        var boundValue = 0;
        var source = Task.FromResult(Either<string, int>.Right(2));

        var result = await source.SelectMany(
            bind: value =>
            {
                boundValue = value;
                return Task.FromResult(Either<string, int>.Right(3));
            },
            project: (left, right) => left + right);

        boundValue.ShouldBe(2);
        result.Match(
            onRight: value => { value.ShouldBe(5); return true; },
            onLeft: _ => false).ShouldBeTrue();
    }

    [Fact]
    public async Task SelectMany_with_async_bind_returns_the_left_value_without_invoking_the_bind()
    {
        var wasExecuted = false;
        var source = Task.FromResult(Either<string, int>.Left("error"));

        var result = await source.SelectMany(
            bind: value =>
            {
                wasExecuted = true;
                return Task.FromResult(Either<string, int>.Right(value + 1));
            },
            project: (left, right) => left + right);

        wasExecuted.ShouldBeFalse();
        result.Match(
            onRight: _ => false,
            onLeft: left => { left.ShouldBe("error"); return true; }).ShouldBeTrue();
    }

    [Fact]
    public async Task SelectMany_with_async_bind_returns_the_left_value_from_the_next_step()
    {
        var source = Task.FromResult(Either<string, int>.Right(2));

        var result = await source.SelectMany(
            bind: _ => Task.FromResult(Either<string, int>.Left("next error")),
            project: (left, right) => left + right);

        result.Match(
            onRight: _ => false,
            onLeft: left => { left.ShouldBe("next error"); return true; }).ShouldBeTrue();
    }

    [Fact]
    public async Task SelectMany_with_sync_bind_projects_the_right_values()
    {
        var boundValue = 0;
        var source = Task.FromResult(Either<string, int>.Right(2));

        var result = await source.SelectMany(
            bind: value =>
            {
                boundValue = value;
                return Either<string, int>.Right(3);
            },
            project: (left, right) => left + right);

        boundValue.ShouldBe(2);
        result.Match(
            onRight: value => { value.ShouldBe(5); return true; },
            onLeft: _ => false).ShouldBeTrue();
    }

    [Fact]
    public async Task SelectMany_with_sync_bind_returns_the_left_value_without_invoking_the_bind()
    {
        var wasExecuted = false;
        var source = Task.FromResult(Either<string, int>.Left("error"));

        var result = await source.SelectMany(
            bind: value =>
            {
                wasExecuted = true;
                return Either<string, int>.Right(value + 1);
            },
            project: (left, right) => left + right);

        wasExecuted.ShouldBeFalse();
        result.Match(
            onRight: _ => false,
            onLeft: left => { left.ShouldBe("error"); return true; }).ShouldBeTrue();
    }

    [Fact]
    public async Task SelectMany_with_sync_bind_returns_the_left_value_from_the_next_step()
    {
        var source = Task.FromResult(Either<string, int>.Right(2));

        var result = await source.SelectMany(
            bind: _ => Either<string, int>.Left("next error"),
            project: (left, right) => left + right);

        result.Match(
            onRight: _ => false,
            onLeft: left => { left.ShouldBe("next error"); return true; }).ShouldBeTrue();
    }
}
