using System;
using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace Monad.Return.Unit.Test;

public class ReturnExtensionsShould
{
    [Fact]
    public async Task Return_a_synchronous_success_return_in_a_task()
    {
        var result = Return<string, int>.Success(42);

        var asyncResult = await result.ToAsync();

        asyncResult.Match(
            onSuccess: value => { value.ShouldBe(42); return true; },
            onError: _ => false).ShouldBeTrue();
    }

    [Fact]
    public async Task Return_a_synchronous_error_return_in_a_task()
    {
        var result = Return<string, int>.Error("error");

        var asyncResult = await result.ToAsync();

        asyncResult.Match(
            onSuccess: _ => false,
            onError: error => { error.ShouldBe("error"); return true; }).ShouldBeTrue();
    }

    [Fact]
    public async Task Return_the_same_task_when_calling_ToAsync_on_an_async_return()
    {
        var result = Task.FromResult(Return<string, int>.Success(42));

        var asyncResult = result.ToAsync();

        asyncResult.ShouldBeSameAs(result);
        (await asyncResult).Match(
            onSuccess: value => { value.ShouldBe(42); return true; },
            onError: _ => false).ShouldBeTrue();
    }

    [Fact]
    public async Task Select_projects_the_success_value()
    {
        var result = Task.FromResult(Return<string, int>.Success(2));

        var selected = await result.Select(value => value * 10);

        selected.Match(
            onSuccess: value => { value.ShouldBe(20); return true; },
            onError: _ => false).ShouldBeTrue();
    }

    [Fact]
    public async Task Select_returns_the_error_value_without_invoking_the_selector()
    {
        var wasExecuted = false;
        var result = Task.FromResult(Return<string, int>.Error("error"));

        var selected = await result.Select(value =>
        {
            wasExecuted = true;
            return value * 10;
        });

        wasExecuted.ShouldBeFalse();
        selected.Match(
            onSuccess: _ => false,
            onError: error => { error.ShouldBe("error"); return true; }).ShouldBeTrue();
    }

    [Fact]
    public async Task Throw_exception_when_selector_is_null()
    {
        var result = Task.FromResult(Return<string, int>.Success(2));
        Func<int, int> selector = null;

        await Should.ThrowAsync<ArgumentNullException>(() => result.Select(selector));
    }

    [Fact]
    public async Task SelectMany_with_async_bind_projects_the_success_values()
    {
        var boundValue = 0;
        var result = Task.FromResult(Return<string, int>.Success(2));

        var selected = await result.SelectMany(
            onSuccess: value =>
            {
                boundValue = value;
                return Task.FromResult(Return<string, int>.Success(3));
            },
            onResult: (original, bound) => original + bound);

        boundValue.ShouldBe(2);
        selected.Match(
            onSuccess: value => { value.ShouldBe(5); return true; },
            onError: _ => false).ShouldBeTrue();
    }

    [Fact]
    public async Task SelectMany_with_async_bind_returns_the_error_value_without_invoking_the_bind()
    {
        var wasExecuted = false;
        var result = Task.FromResult(Return<string, int>.Error("error"));

        var selected = await result.SelectMany(
            onSuccess: value =>
            {
                wasExecuted = true;
                return Task.FromResult(Return<string, int>.Success(value + 1));
            },
            onResult: (original, bound) => original + bound);

        wasExecuted.ShouldBeFalse();
        selected.Match(
            onSuccess: _ => false,
            onError: error => { error.ShouldBe("error"); return true; }).ShouldBeTrue();
    }

    [Fact]
    public async Task SelectMany_with_async_bind_returns_the_error_value_from_the_next_step()
    {
        var result = Task.FromResult(Return<string, int>.Success(2));

        var selected = await result.SelectMany(
            onSuccess: _ => Task.FromResult(Return<string, int>.Error("next error")),
            onResult: (original, bound) => original + bound);

        selected.Match(
            onSuccess: _ => false,
            onError: error => { error.ShouldBe("next error"); return true; }).ShouldBeTrue();
    }

    [Fact]
    public async Task SelectMany_with_sync_bind_projects_the_success_values()
    {
        var boundValue = 0;
        var result = Task.FromResult(Return<string, int>.Success(2));

        var selected = await result.SelectMany(
            onSuccess: value =>
            {
                boundValue = value;
                return Return<string, int>.Success(3);
            },
            onResult: (original, bound) => original + bound);

        boundValue.ShouldBe(2);
        selected.Match(
            onSuccess: value => { value.ShouldBe(5); return true; },
            onError: _ => false).ShouldBeTrue();
    }

    [Fact]
    public async Task SelectMany_with_sync_bind_returns_the_error_value_without_invoking_the_bind()
    {
        var wasExecuted = false;
        var result = Task.FromResult(Return<string, int>.Error("error"));

        var selected = await result.SelectMany(
            onSuccess: value =>
            {
                wasExecuted = true;
                return Return<string, int>.Success(value + 1);
            },
            onResult: (original, bound) => original + bound);

        wasExecuted.ShouldBeFalse();
        selected.Match(
            onSuccess: _ => false,
            onError: error => { error.ShouldBe("error"); return true; }).ShouldBeTrue();
    }

    [Fact]
    public async Task SelectMany_with_sync_bind_returns_the_error_value_from_the_next_step()
    {
        var result = Task.FromResult(Return<string, int>.Success(2));

        var selected = await result.SelectMany(
            onSuccess: _ => Return<string, int>.Error("next error"),
            onResult: (original, bound) => original + bound);

        selected.Match(
            onSuccess: _ => false,
            onError: error => { error.ShouldBe("next error"); return true; }).ShouldBeTrue();
    }

    [Fact]
    public async Task Throw_exception_when_async_onSuccess_is_null()
    {
        var result = Task.FromResult(Return<string, int>.Success(2));
        Func<int, Task<IReturn<string, int>>> onSuccess = null;
        Func<int, int, int> onResult = (original, bound) => original + bound;

        await Should.ThrowAsync<ArgumentNullException>(() => result.SelectMany(onSuccess, onResult));
    }

    [Fact]
    public async Task Throw_exception_when_async_onResult_is_null()
    {
        var result = Task.FromResult(Return<string, int>.Success(2));
        Func<int, Task<IReturn<string, int>>> onSuccess = value =>
            Task.FromResult(Return<string, int>.Success(value + 1));
        Func<int, int, int> onResult = null;

        await Should.ThrowAsync<ArgumentNullException>(() => result.SelectMany(onSuccess, onResult));
    }

    [Fact]
    public async Task Throw_exception_when_sync_onSuccess_is_null()
    {
        var result = Task.FromResult(Return<string, int>.Success(2));
        Func<int, IReturn<string, int>> onSuccess = null;
        Func<int, int, int> onResult = (original, bound) => original + bound;

        await Should.ThrowAsync<ArgumentNullException>(() => result.SelectMany(onSuccess, onResult));
    }

    [Fact]
    public async Task Throw_exception_when_sync_onResult_is_null()
    {
        var result = Task.FromResult(Return<string, int>.Success(2));
        Func<int, IReturn<string, int>> onSuccess = value =>
            Return<string, int>.Success(value + 1);
        Func<int, int, int> onResult = null;

        await Should.ThrowAsync<ArgumentNullException>(() => result.SelectMany(onSuccess, onResult));
    }
}
