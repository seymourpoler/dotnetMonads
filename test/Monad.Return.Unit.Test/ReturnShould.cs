using System;
using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace Monad.Return.Unit.Test;

public class ReturnShould
{
    [Fact]
    public void Create_a_success_return()
    {
        var result = Return<Error, Success>.Success(new Success());

        result.ShouldBeOfType<Success<Error, Success>>();
    }

    [Fact]
    public void Create_an_error_return()
    {
        var result = Return<Error, Success>.Error(new Error());

        result.ShouldBeOfType<Error<Error, Success>>();
    }

    [Fact]
    public void Throw_exception_when_creating_a_success_return_with_null_value()
    {
        var action = () => Return<Error, Success>.Success(null);

        action.ShouldThrow<ArgumentNullException>();
    }

    [Fact]
    public void Throw_exception_when_creating_an_error_return_with_null_value()
    {
        var action = () => Return<Error, Success>.Error(null);

        action.ShouldThrow<ArgumentNullException>();
    }

    [Fact]
    public void Throw_exception_when_binding_a_success_return_with_a_null_function()
    {
        var result = Return<Error, Success>.Success(new Success());
        Func<Success, IReturn<Error, AnotherSuccess>> function = null;

        var action = () => { result.Bind(function); };

        action.ShouldThrow<ArgumentNullException>();
    }

    [Fact]
    public void Return_other_success_return_when_binding_with_a_function()
    {
        var result = Return<Error, Success>.Success(new Success());
        var wasExecuted = false;
        Func<Success, IReturn<Error, AnotherSuccess>> function = _ =>
        {
            wasExecuted = true;
            return Return<Error, AnotherSuccess>.Success(new AnotherSuccess());
        };

        var bound = result.Bind(function);

        bound.ShouldBeOfType<Success<Error, AnotherSuccess>>();
        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public void Invoke_function_when_binding_a_success_return_with_null_value()
    {
        var result = new Success<Error, Success>(null);
        var wasExecuted = false;
        Func<Success, IReturn<Error, AnotherSuccess>> function = value =>
        {
            value.ShouldBeNull();
            wasExecuted = true;
            return Return<Error, AnotherSuccess>.Success(new AnotherSuccess());
        };

        var bound = result.Bind(function);

        bound.ShouldBeOfType<Success<Error, AnotherSuccess>>();
        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public async Task Throw_exception_when_binding_async_a_success_return_with_a_null_function()
    {
        var result = Return<Error, Success>.Success(new Success());
        Func<Success, Task<IReturn<Error, AnotherSuccess>>> function = null;

        await Should.ThrowAsync<ArgumentNullException>(() => result.BindAsync(function));
    }

    [Fact]
    public async Task Return_other_success_return_when_binding_async_with_a_function()
    {
        var result = Return<Error, Success>.Success(new Success());
        var wasExecuted = false;
        Func<Success, Task<IReturn<Error, AnotherSuccess>>> function = async _ =>
        {
            await Task.Yield();
            wasExecuted = true;
            return Return<Error, AnotherSuccess>.Success(new AnotherSuccess());
        };

        var bound = await result.BindAsync(function);

        bound.ShouldBeOfType<Success<Error, AnotherSuccess>>();
        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public async Task Invoke_function_when_binding_async_a_success_return_with_null_value()
    {
        var result = new Success<Error, Success>(null);
        var wasExecuted = false;
        Func<Success, Task<IReturn<Error, AnotherSuccess>>> function = async value =>
        {
            await Task.Yield();
            value.ShouldBeNull();
            wasExecuted = true;
            return Return<Error, AnotherSuccess>.Success(new AnotherSuccess());
        };

        var bound = await result.BindAsync(function);

        bound.ShouldBeOfType<Success<Error, AnotherSuccess>>();
        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public void Throw_exception_when_binding_an_error_return_with_a_null_function()
    {
        var result = Return<Error, Success>.Error(new Error());
        Func<Success, IReturn<Error, AnotherSuccess>> function = null;

        var action = () => { result.Bind(function); };

        action.ShouldThrow<ArgumentNullException>();
    }

    [Fact]
    public void Return_error_return_when_binding_with_a_function()
    {
        var result = Return<Error, Success>.Error(new Error());
        var wasExecuted = false;
        Func<Success, IReturn<Error, AnotherSuccess>> function = _ =>
        {
            wasExecuted = true;
            return Return<Error, AnotherSuccess>.Success(new AnotherSuccess());
        };

        var bound = result.Bind(function);

        bound.ShouldBeOfType<Error<Error, AnotherSuccess>>();
        wasExecuted.ShouldBeFalse();
    }

    [Fact]
    public void Return_error_return_when_binding_with_null_value_without_invoking_function()
    {
        var result = new Error<Error, Success>(null);
        var wasExecuted = false;
        Func<Success, IReturn<Error, AnotherSuccess>> function = _ =>
        {
            wasExecuted = true;
            return Return<Error, AnotherSuccess>.Success(new AnotherSuccess());
        };

        var bound = result.Bind(function);

        bound.ShouldBeOfType<Error<Error, AnotherSuccess>>();
        wasExecuted.ShouldBeFalse();
    }

    [Fact]
    public async Task Throw_exception_when_binding_async_an_error_return_with_a_null_function()
    {
        var result = Return<Error, Success>.Error(new Error());
        Func<Success, Task<IReturn<Error, AnotherSuccess>>> function = null;

        await Should.ThrowAsync<ArgumentNullException>(() => result.BindAsync(function));
    }

    [Fact]
    public async Task Return_error_return_when_binding_async_with_a_function()
    {
        var result = Return<Error, Success>.Error(new Error());
        var wasExecuted = false;
        Func<Success, Task<IReturn<Error, AnotherSuccess>>> function = async _ =>
        {
            await Task.Yield();
            wasExecuted = true;
            return Return<Error, AnotherSuccess>.Success(new AnotherSuccess());
        };

        var bound = await result.BindAsync(function);

        bound.ShouldBeOfType<Error<Error, AnotherSuccess>>();
        wasExecuted.ShouldBeFalse();
    }

    [Fact]
    public async Task Return_error_return_when_binding_async_with_null_value_without_invoking_function()
    {
        var result = new Error<Error, Success>(null);
        var wasExecuted = false;
        Func<Success, Task<IReturn<Error, AnotherSuccess>>> function = async _ =>
        {
            await Task.Yield();
            wasExecuted = true;
            return Return<Error, AnotherSuccess>.Success(new AnotherSuccess());
        };

        var bound = await result.BindAsync(function);

        bound.ShouldBeOfType<Error<Error, AnotherSuccess>>();
        wasExecuted.ShouldBeFalse();
    }

    [Fact]
    public void Throw_exception_when_matching_a_success_return_with_a_null_function()
    {
        var result = Return<Error, Success>.Success(new Success());
        Func<Success, Thing> onSuccess = null;
        Func<Error, Thing> onError = _ => new Thing();

        var action = () => { result.Match(onSuccess, onError); };

        action.ShouldThrow<ArgumentNullException>();
    }

    [Fact]
    public void Match_a_success_return_with_a_function()
    {
        var result = Return<Error, Success>.Success(new Success());
        var wasExecuted = false;
        Func<Success, Thing> onSuccess = _ =>
        {
            wasExecuted = true;
            return new Thing();
        };

        var matched = result.Match(onSuccess, null);

        matched.ShouldBeOfType<Thing>();
        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public void Match_a_success_return_with_null_value()
    {
        var result = new Success<Error, Success>(null);
        var wasExecuted = false;
        Func<Success, Thing> onSuccess = value =>
        {
            value.ShouldBeNull();
            wasExecuted = true;
            return new Thing();
        };

        var matched = result.Match(onSuccess, null);

        matched.ShouldBeOfType<Thing>();
        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public async Task Throw_exception_when_matching_async_a_success_return_with_a_null_function()
    {
        var result = Return<Error, Success>.Success(new Success());
        Func<Success, Task<Thing>> onSuccess = null;
        Func<Error, Task<Thing>> onError = _ => Task.FromResult(new Thing());

        await Should.ThrowAsync<ArgumentNullException>(() => result.MatchAsync(onSuccess, onError));
    }

    [Fact]
    public async Task Match_async_a_success_return_with_a_function()
    {
        var result = Return<Error, Success>.Success(new Success());
        var wasExecuted = false;
        Func<Success, Task<Thing>> onSuccess = async _ =>
        {
            await Task.Yield();
            wasExecuted = true;
            return new Thing();
        };

        var matched = await result.MatchAsync(onSuccess, null);

        matched.ShouldBeOfType<Thing>();
        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public void Throw_exception_when_matching_an_error_return_with_a_null_function()
    {
        var result = Return<Error, Success>.Error(new Error());
        Func<Success, Thing> onSuccess = null;
        Func<Error, Thing> onError = null;

        var action = () => { result.Match(onSuccess, onError); };

        action.ShouldThrow<ArgumentNullException>();
    }

    [Fact]
    public void Match_an_error_return_with_a_function()
    {
        var result = Return<Error, Success>.Error(new Error());
        var wasExecuted = false;
        Func<Error, Thing> onError = _ =>
        {
            wasExecuted = true;
            return new Thing();
        };

        var matched = result.Match(null, onError);

        matched.ShouldBeOfType<Thing>();
        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public void Match_an_error_return_with_null_value()
    {
        var result = new Error<Error, Success>(null);
        var wasExecuted = false;
        Func<Error, Thing> onError = value =>
        {
            value.ShouldBeNull();
            wasExecuted = true;
            return new Thing();
        };

        var matched = result.Match(null, onError);

        matched.ShouldBeOfType<Thing>();
        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public async Task Throw_exception_when_matching_async_an_error_return_with_a_null_function()
    {
        var result = Return<Error, Success>.Error(new Error());
        Func<Success, Task<Thing>> onSuccess = null;
        Func<Error, Task<Thing>> onError = null;

        await Should.ThrowAsync<ArgumentNullException>(() => result.MatchAsync(onSuccess, onError));
    }

    [Fact]
    public async Task Match_async_an_error_return_with_a_function()
    {
        var result = Return<Error, Success>.Error(new Error());
        var wasExecuted = false;
        Func<Error, Task<Thing>> onError = async _ =>
        {
            await Task.Yield();
            wasExecuted = true;
            return new Thing();
        };

        var matched = await result.MatchAsync(null, onError);

        matched.ShouldBeOfType<Thing>();
        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public void Invoke_action_when_calling_IfError_on_an_error_return()
    {
        var result = Return<Error, Success>.Error(new Error());
        var wasExecuted = false;

        result.IfError(() => { wasExecuted = true; });

        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public void Not_invoke_action_when_calling_IfSuccess_on_an_error_return()
    {
        var result = Return<Error, Success>.Error(new Error());
        var wasExecuted = false;

        result.IfSuccess(() => { wasExecuted = true; });

        wasExecuted.ShouldBeFalse();
    }

    [Fact]
    public void Throw_exception_when_calling_IfError_on_an_error_return_with_a_null_action()
    {
        var result = Return<Error, Success>.Error(new Error());
        Action action = null;

        Should.Throw<ArgumentNullException>(() => result.IfError(action));
    }

    [Fact]
    public void Throw_exception_when_calling_IfSuccess_on_an_error_return_with_a_null_action()
    {
        var result = Return<Error, Success>.Error(new Error());
        Action action = null;

        Should.Throw<ArgumentNullException>(() => result.IfSuccess(action));
    }

    [Fact]
    public void Invoke_action_when_calling_IfSuccess_on_a_success_return()
    {
        var result = Return<Error, Success>.Success(new Success());
        var wasExecuted = false;

        result.IfSuccess(() => { wasExecuted = true; });

        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public void Not_invoke_action_when_calling_IfError_on_a_success_return()
    {
        var result = Return<Error, Success>.Success(new Success());
        var wasExecuted = false;

        result.IfError(() => { wasExecuted = true; });

        wasExecuted.ShouldBeFalse();
    }

    [Fact]
    public void Throw_exception_when_calling_IfError_on_a_success_return_with_a_null_action()
    {
        var result = Return<Error, Success>.Success(new Success());
        Action action = null;

        Should.Throw<ArgumentNullException>(() => result.IfError(action));
    }

    [Fact]
    public void Throw_exception_when_calling_IfSuccess_on_a_success_return_with_a_null_action()
    {
        var result = Return<Error, Success>.Success(new Success());
        Action action = null;

        Should.Throw<ArgumentNullException>(() => result.IfSuccess(action));
    }

    [Fact]
    public async Task Invoke_async_action_when_calling_IfErrorAsync_on_an_error_return()
    {
        var result = Return<Error, Success>.Error(new Error());
        var wasExecuted = false;

        await result.IfErrorAsync(async () =>
        {
            await Task.Yield();
            wasExecuted = true;
        });

        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public async Task Not_invoke_async_action_when_calling_IfSuccessAsync_on_an_error_return()
    {
        var result = Return<Error, Success>.Error(new Error());
        var wasExecuted = false;

        await result.IfSuccessAsync(async () =>
        {
            await Task.Yield();
            wasExecuted = true;
        });

        wasExecuted.ShouldBeFalse();
    }

    [Fact]
    public async Task Throw_exception_when_calling_IfErrorAsync_on_an_error_return_with_a_null_action()
    {
        var result = Return<Error, Success>.Error(new Error());
        Func<Task> action = null;

        await Should.ThrowAsync<ArgumentNullException>(() => result.IfErrorAsync(action));
    }

    [Fact]
    public async Task Throw_exception_when_calling_IfSuccessAsync_on_an_error_return_with_a_null_action()
    {
        var result = Return<Error, Success>.Error(new Error());
        Func<Task> action = null;

        await Should.ThrowAsync<ArgumentNullException>(() => result.IfSuccessAsync(action));
    }

    [Fact]
    public async Task Invoke_async_action_when_calling_IfSuccessAsync_on_a_success_return()
    {
        var result = Return<Error, Success>.Success(new Success());
        var wasExecuted = false;

        await result.IfSuccessAsync(async () =>
        {
            await Task.Yield();
            wasExecuted = true;
        });

        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public async Task Not_invoke_async_action_when_calling_IfErrorAsync_on_a_success_return()
    {
        var result = Return<Error, Success>.Success(new Success());
        var wasExecuted = false;

        await result.IfErrorAsync(async () =>
        {
            await Task.Yield();
            wasExecuted = true;
        });

        wasExecuted.ShouldBeFalse();
    }

    [Fact]
    public async Task Throw_exception_when_calling_IfErrorAsync_on_a_success_return_with_a_null_action()
    {
        var result = Return<Error, Success>.Success(new Success());
        Func<Task> action = null;

        await Should.ThrowAsync<ArgumentNullException>(() => result.IfErrorAsync(action));
    }

    [Fact]
    public async Task Throw_exception_when_calling_IfSuccessAsync_on_a_success_return_with_a_null_action()
    {
        var result = Return<Error, Success>.Success(new Success());
        Func<Task> action = null;

        await Should.ThrowAsync<ArgumentNullException>(() => result.IfSuccessAsync(action));
    }

    internal class AnotherSuccess { }
    internal class Success { }
    internal class Error { }
    internal class Thing { }
}
