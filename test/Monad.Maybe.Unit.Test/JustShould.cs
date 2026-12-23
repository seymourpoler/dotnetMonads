using System;
using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace Monad.Maybe.Unit.Test;

public class JustShould
{
    [Fact]
    public void Throws_exception_when_function_is_null()
    {
        var mayBe = Just<string>.Of("some value");
        Func<string, IMaybe<bool>> function = null;

        var action = () => { mayBe.Bind(function); };

        action.ShouldThrow<ArgumentNullException>();
    }

    [Fact]
    public void Bind_with_value()
    {
        var mayBe = Just<string>.Of("some value");

        var result = mayBe.Bind<bool>(x => Maybe<bool>.Of(x.Contains("some")));

        result.ShouldBeOfType<Just<bool>>();
    }

    [Fact]
    public async Task Throws_exception_when_async_function_is_null()
    {
        var mayBe = Just<string>.Of("some value");
        Func<string, Task<IMaybe<bool>>> function = null;

        await Should.ThrowAsync<ArgumentNullException>(() => mayBe.BindAsync(function));
    }

    [Fact]
    public async Task Bind_async_with_value()
    {
        var mayBe = Just<string>.Of("some value");

        var result = await mayBe.BindAsync<bool>(async x =>
        {
            await Task.Yield();
            return Maybe<bool>.Of(x.Contains("some"));
        });

        result.ShouldBeOfType<Just<bool>>();
        result.Match(value => value, () => false).ShouldBeTrue();
    }

    [Fact]
    public async Task Throw_exception_when_matching_async_with_null_function()
    {
        var mayBe = Just<string>.Of("some value");
        Func<string, Task<bool>> function = null;

        await Should.ThrowAsync<ArgumentNullException>(async () => await mayBe.MatchAsync(function, null));
    }

    [Fact]
    public async Task Return_value_in_async_Matching()
    {
        var mayBe = Just<string>.Of("some value");
        Func<string, Task<bool>> function = async value =>
        {
            await Task.Yield();
            return value.Contains("some");
        };

        var result = await mayBe.MatchAsync(function, null);

        result.ShouldBeTrue();
    }

    [Fact]
    public void Throw_exception_when_matching_with_null_function()
    {
        var mayBe = Just<string>.Of("some value");
        Func<string, bool> function = null;

        var action = () => { mayBe.Match(function, null); };

        action.ShouldThrow<ArgumentNullException>();
    }

    [Fact]
    public void Return_value_in_Matching()
    {
        var mayBe = Just<string>.Of("some value");
        Func<string, bool> function = (value) => value.Contains("some");

        var result = mayBe.Match(function, null);

        result.ShouldBeTrue();
    }
}
