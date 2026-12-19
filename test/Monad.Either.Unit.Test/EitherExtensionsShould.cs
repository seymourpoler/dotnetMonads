using System;
using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace Monad.Either.Unit.Test;

public class EitherExtensionsShould
{
    [Fact]
    public async Task Return_a_synchronous_right_either_in_a_task()
    {
        var either = Either<string, int>.Right(42);

        var result = await either.ToAsync();

        result.Match(
            onRight: value => { value.ShouldBe(42); return true; },
            onLeft: _ => false).ShouldBeTrue();
    }

    [Fact]
    public async Task Return_a_synchronous_left_either_in_a_task()
    {
        var either = Either<string, int>.Left("error");

        var result = await either.ToAsync();

        result.Match(
            onRight: _ => false,
            onLeft: left => { left.ShouldBe("error"); return true; }).ShouldBeTrue();
    }

    [Fact]
    public async Task Return_the_same_task_when_calling_ToAsync_on_an_async_either()
    {
        var either = Task.FromResult(Either<string, int>.Right(42));

        var result = either.ToAsync();

        result.ShouldBeSameAs(either);
        (await result).Match(
            onRight: value => { value.ShouldBe(42); return true; },
            onLeft: _ => false).ShouldBeTrue();
    }

    [Fact]
    public async Task Select_projects_the_right_value()
    {
        var either = Task.FromResult(Either<string, int>.Right(2));

        var result = await either.Select(value => value * 10);

        result.Match(
            onRight: value => { value.ShouldBe(20); return true; },
            onLeft: _ => false).ShouldBeTrue();
    }

    [Fact]
    public async Task Select_returns_the_left_value_without_invoking_the_selector()
    {
        var wasExecuted = false;
        var either = Task.FromResult(Either<string, int>.Left("error"));

        var result = await either.Select(value =>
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
        var aValue = 0;
        var either = Task.FromResult(Either<string, int>.Right(2));

        var result = await either.SelectMany(
            onLeft: value =>
            {
                aValue = value;
                return Task.FromResult(Either<string, int>.Right(3));
            },
            onRight: (left, right) => left + right);

        aValue.ShouldBe(2);
        result.Match(
            onRight: value => { value.ShouldBe(5); return true; },
            onLeft: _ => false).ShouldBeTrue();
    }

    [Fact]
    public async Task SelectMany_with_async_bind_returns_the_left_value_without_invoking_the_bind()
    {
        var wasExecuted = false;
        var either = Task.FromResult(Either<string, int>.Left("error"));

        var result = await either.SelectMany(
            onLeft: value =>
            {
                wasExecuted = true;
                return Task.FromResult(Either<string, int>.Right(value + 1));
            },
            onRight: (left, right) => left + right);

        wasExecuted.ShouldBeFalse();
        result.Match(
            onRight: _ => false,
            onLeft: left => { left.ShouldBe("error"); return true; }).ShouldBeTrue();
    }

    [Fact]
    public async Task SelectMany_with_async_bind_returns_the_left_value_from_the_next_step()
    {
        var either = Task.FromResult(Either<string, int>.Right(2));

        var result = await either.SelectMany(
            onLeft: _ => Task.FromResult(Either<string, int>.Left("next error")),
            onRight: (left, right) => left + right);

        result.Match(
            onRight: _ => false,
            onLeft: left => { left.ShouldBe("next error"); return true; }).ShouldBeTrue();
    }

    [Fact]
    public async Task SelectMany_with_sync_bind_projects_the_right_values()
    {
        var boundValue = 0;
        var either = Task.FromResult(Either<string, int>.Right(2));

        var result = await either.SelectMany(
            onLeft: value =>
            {
                boundValue = value;
                return Either<string, int>.Right(3);
            },
            onRight: (left, right) => left + right);

        boundValue.ShouldBe(2);
        result.Match(
            onRight: value => { value.ShouldBe(5); return true; },
            onLeft: _ => false).ShouldBeTrue();
    }

    [Fact]
    public async Task SelectMany_with_sync_bind_returns_the_left_value_without_invoking_the_bind()
    {
        var wasExecuted = false;
        var either = Task.FromResult(Either<string, int>.Left("error"));

        var result = await either.SelectMany(
            onLeft: value =>
            {
                wasExecuted = true;
                return Either<string, int>.Right(value + 1);
            },
            onRight: (left, right) => left + right);

        wasExecuted.ShouldBeFalse();
        result.Match(
            onRight: _ => false,
            onLeft: left => { left.ShouldBe("error"); return true; }).ShouldBeTrue();
    }

    [Fact]
    public async Task SelectMany_with_sync_bind_returns_the_left_value_from_the_next_step()
    {
        var either = Task.FromResult(Either<string, int>.Right(2));

        var result = await either.SelectMany(
            onLeft: _ => Either<string, int>.Left("next error"),
            onRight: (left, right) => left + right);

        result.Match(
            onRight: _ => false,
            onLeft: left => { left.ShouldBe("next error"); return true; }).ShouldBeTrue();
    }

    [Fact]
    public async Task Throw_exception_when_selector_is_null()
    {
        var either = Task.FromResult(Either<string, int>.Right(2));
        Func<int, int> selector = null;

        await Should.ThrowAsync<ArgumentNullException>(() => either.Select(selector));
    }

    [Fact]
    public async Task Throw_exception_when_async_onLeft_is_null()
    {
        var either = Task.FromResult(Either<string, int>.Right(2));
        Func<int, Task<IEither<string, int>>> onLeft = null;
        Func<int, int, int> onRight = (left, right) => left + right;

        await Should.ThrowAsync<ArgumentNullException>(() => either.SelectMany(onLeft, onRight));
    }

    [Fact]
    public async Task Throw_exception_when_async_onRight_is_null()
    {
        var either = Task.FromResult(Either<string, int>.Right(2));
        Func<int, Task<IEither<string, int>>> onLeft = value => Task.FromResult(Either<string, int>.Right(value + 1));
        Func<int, int, int> onRight = null;

        await Should.ThrowAsync<ArgumentNullException>(() => either.SelectMany(onLeft, onRight));
    }

    [Fact]
    public async Task Throw_exception_when_sync_onLeft_is_null()
    {
        var either = Task.FromResult(Either<string, int>.Right(2));
        Func<int, IEither<string, int>> onLeft = null;
        Func<int, int, int> onRight = (left, right) => left + right;

        await Should.ThrowAsync<ArgumentNullException>(() => either.SelectMany(onLeft, onRight));
    }

    [Fact]
    public async Task Throw_exception_when_sync_onRight_is_null()
    {
        var either = Task.FromResult(Either<string, int>.Right(2));
        Func<int, IEither<string, int>> onLeft = value =>
            Either<string, int>.Right(value + 1);
        Func<int, int, int> onRight = null;

        await Should.ThrowAsync<ArgumentNullException>(() => either.SelectMany(onLeft, onRight));
    }
}
