using System;
using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace Monad.Maybe.Unit.Test;

public class NoneShould
{
    [Fact]
    public void Throw_exception_when_binding_with_a_function_which_is_null()
    {
        var mayBe = None<string>.Of();
        Func<string, IMaybe<bool>> function = null;

        var action = () => { mayBe.Bind(function); };

        action.ShouldThrow<ArgumentNullException>();
    }

    [Fact]
    public void Bind_with_optional_when_has_no_value()
    {
        var mayBe = None<string>.Of();

        var result = mayBe.Bind(x => None<User>.Of());

        result.ShouldBeOfType<None<User>>();
    }

    [Fact]
    public void Throw_exception_when_function_without_maybe_is_null()
    {
        var mayBe = Maybe<string>.None;
        Func<string, IMaybe<bool>> function = null;
        var action = () => { mayBe.Bind(function); };

        action.ShouldThrow<ArgumentNullException>();
    }

    [Fact]
    public void Bind_without_optional_when_has_no_value()
    {
        var mayBe = None<string>.Of();

        var result = mayBe.Bind(x => None<User>.Of());

        result.ShouldBeOfType<None<User>>();
    }

    [Fact]
    public async Task Throw_exception_when_binding_async_with_a_function_which_is_null()
    {
        var mayBe = None<string>.Of();
        Func<string, Task<IMaybe<bool>>> function = null;

        await Should.ThrowAsync<ArgumentNullException>(() => mayBe.BindAsync(function));
    }

    [Fact]
    public async Task Bind_async_without_value_returns_none_without_invoking_function()
    {
        var mayBe = None<string>.Of();
        var wasExecuted = false;
        Func<string, Task<IMaybe<User>>> function = async _ =>
        {
            await Task.Yield();
            wasExecuted = true;
            return Maybe<User>.Of(new User());
        };

        var result = await mayBe.BindAsync(function);

        result.ShouldBeOfType<None<User>>();
        wasExecuted.ShouldBeFalse();
    }

    [Fact]
    public async Task Throw_exception_when_matching_async_with_a_function_which_is_null()
    {
        var mayBe = None<string>.Of();

        await Should.ThrowAsync<ArgumentNullException>(async () => await mayBe.MatchAsync(value => Task.FromResult(value), null));
    }

    [Fact]
    public async Task Matching_async_with_a_function_which_is_not_null()
    {
        var mayBe = None<string>.Of();
        Func<Task<bool>> function = async () =>
        {
            await Task.Yield();
            return true;
        };

        var result = await mayBe.MatchAsync(null, function);

        result.ShouldBeTrue();
    }

    [Fact]
    public void Throw_exception_when_matching_with_a_function_which_is_null()
    {
        var mayBe = None<string>.Of();

        var action = () => { mayBe.Match(value => value, null); };

        action.ShouldThrow<ArgumentNullException>();
    }

    [Fact]
    public void Matching_with_a_function_which_is_null()
    {
        var mayBe = None<string>.Of();

        var result = mayBe.Match(null, () => true);

        result.ShouldBe(true);
    }
}
