using System;
using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace Monad.Either.Unit.Test;

public class EitherShould
{
    [Fact]
    public void Create_a_right_either()
    {
        var either = Either<Left, Right>.Right(new Right());

        either.ShouldBeOfType<Right<Left, Right>>();
    }

    [Fact]
    public void Throw_exception_when_creating_a_right_either_with_null_value()
    {
        var action = () => Either<Left, Right>.Right(null);

        action.ShouldThrow<ArgumentNullException>();
    }

    [Fact]
    public void Throw_exception_when_creating_a_left_either_with_null_value()
    {
        var action = () => Either<Left, Right>.Left(null);

        action.ShouldThrow<ArgumentNullException>();
    }

    [Fact]
    public void Throw_exception_when_binding_a_right_either_with_a_function_is_null()
    {
        var either = Either<Left, Right>.Right(new Right());
        Func<Right, IEither<Left, AnotherRight>> function = null;

        var action = () => { either.Bind(function); };

        action.ShouldThrow<ArgumentNullException>();
    }

    [Fact]
    public void Return_other_right_either_when_binding_with_a_function()
    {
        var either = Either<Left, Right>.Right(new Right());
        var wasExecuted = false;
        Func<Right, IEither<Left, AnotherRight>> function = _ =>
        {
            wasExecuted = true;
            return Either<Left, AnotherRight>.Right(new AnotherRight());
        };

        var result = either.Bind(function);

        result.ShouldBeOfType<Right<Left, AnotherRight>>();
        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public void Invoke_function_when_binding_a_right_either_with_null_value()
    {
        var either = new Right<Left, Right>(null);
        var wasExecuted = false;
        Func<Right, IEither<Left, AnotherRight>> function = value =>
        {
            value.ShouldBeNull();
            wasExecuted = true;
            return Either<Left, AnotherRight>.Right(new AnotherRight());
        };

        var result = either.Bind(function);

        result.ShouldBeOfType<Right<Left, AnotherRight>>();
        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public async Task Throw_exception_when_binding_async_a_right_either_with_a_function_is_null()
    {
        var either = Either<Left, Right>.Right(new Right());
        Func<Right, Task<IEither<Left, AnotherRight>>> function = null;

        await Should.ThrowAsync<ArgumentNullException>(() => either.BindAsync(function));
    }

    [Fact]
    public async Task Return_other_right_either_when_binding_async_with_a_function()
    {
        var either = Either<Left, Right>.Right(new Right());
        var wasExecuted = false;
        Func<Right, Task<IEither<Left, AnotherRight>>> function = async _ =>
        {
            await Task.Yield();
            wasExecuted = true;
            return Either<Left, AnotherRight>.Right(new AnotherRight());
        };

        var result = await either.BindAsync(function);

        result.ShouldBeOfType<Right<Left, AnotherRight>>();
        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public async Task Invoke_function_when_binding_async_a_right_either_with_null_value()
    {
        var either = new Right<Left, Right>(null);
        var wasExecuted = false;
        Func<Right, Task<IEither<Left, AnotherRight>>> function = async value =>
        {
            await Task.Yield();
            value.ShouldBeNull();
            wasExecuted = true;
            return Either<Left, AnotherRight>.Right(new AnotherRight());
        };

        var result = await either.BindAsync(function);

        result.ShouldBeOfType<Right<Left, AnotherRight>>();
        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public async Task Throw_exception_when_binding_async_an_left_either_with_a_function_is_null()
    {
        var either = Either<Left, Right>.Left(new Left());
        Func<Right, Task<IEither<Left, AnotherRight>>> function = null;

        await Should.ThrowAsync<ArgumentNullException>(async () => await either.BindAsync(function));
    }

    [Fact]
    public async Task Return_left_either_when_binding_async_with_a_function()
    {
        var either = Either<Left, Right>.Left(new Left());
        var wasExecuted = false;
        Func<Right, Task<IEither<Left, AnotherRight>>> function = async _ =>
        {
            await Task.Yield();
            wasExecuted = true;
            return Either<Left, AnotherRight>.Right(new AnotherRight());
        };

        var result = await either.BindAsync(function);

        result.ShouldBeOfType<Left<Left, AnotherRight>>();
        wasExecuted.ShouldBeFalse();
    }

    [Fact]
    public async Task Return_left_either_when_binding_async_with_null_value_without_invoking_function()
    {
        var either = new Left<Left, Right>(null);
        var wasExecuted = false;
        Func<Right, Task<IEither<Left, AnotherRight>>> function = async _ =>
        {
            await Task.Yield();
            wasExecuted = true;
            return Either<Left, AnotherRight>.Right(new AnotherRight());
        };

        var result = await either.BindAsync(function);

        result.ShouldBeOfType<Left<Left, AnotherRight>>();
        wasExecuted.ShouldBeFalse();
    }

    [Fact]
    public void Throw_exception_when_matching_a_right_either_with_a_function_is_null()
    {
        var either = Either<Left, Right>.Right(new Right());
        Func<Right, Thing> onRight = null;
        Func<Left, Thing> onLeft = _ => new Thing();

        var action = () => { either.Match(onRight, onLeft); };

        action.ShouldThrow<ArgumentNullException>();
    }

    [Fact]
    public void Match_a_right_either_with_a_function()
    {
        var either = Either<Left, Right>.Right(new Right());
        var wasExecuted = false;
        Func<Right, Thing> function = _ =>
        {
            wasExecuted = true;
            return new Thing();
        };

        var result = either.Match(function, null);

        result.ShouldBeOfType<Thing>();
        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public void Match_a_right_either_with_null_value()
    {
        var either = new Right<Left, Right>(null);
        var wasExecuted = false;
        Func<Right, Thing> function = value =>
        {
            value.ShouldBeNull();
            wasExecuted = true;
            return new Thing();
        };

        var result = either.Match(function, null);

        result.ShouldBeOfType<Thing>();
        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public async Task Throw_exception_when_matching_async_a_right_either_with_a_function_is_null()
    {
        var either = Either<Left, Right>.Right(new Right());
        Func<Right, Task<Thing>> onRight = null;
        Func<Left, Task<Thing>> onLeft = _ => Task.FromResult(new Thing());

        await Should.ThrowAsync<ArgumentNullException>(async () => await either.MatchAsync(onRight, onLeft));
    }

    [Fact]
    public async Task Match_async_a_right_either_with_a_function()
    {
        var either = Either<Left, Right>.Right(new Right());
        var wasExecuted = false;
        Func<Right, Task<Thing>> onRight = async _ =>
        {
            await Task.Yield();
            wasExecuted = true;
            return new Thing();
        };

        var result = await either.MatchAsync(onRight, null);

        result.ShouldBeOfType<Thing>();
        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public async Task Match_async_a_right_either_with_null_value()
    {
        var either = new Right<Left, Right>(null);
        var wasExecuted = false;
        Func<Right, Task<Thing>> onRight = async value =>
        {
            await Task.Yield();
            value.ShouldBeNull();
            wasExecuted = true;
            return new Thing();
        };

        var result = await either.MatchAsync(onRight, null);

        result.ShouldBeOfType<Thing>();
        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public void Create_an_left_either()
    {
        var either = Either<Left, Right>.Left(new Left());

        either.ShouldBeOfType<Left<Left, Right>>();
    }

    [Fact]
    public void Throw_exception_when_binding_an_left_either_with_a_function_is_null()
    {
        var either = Either<Left, Right>.Left(new Left());
        Func<Right, IEither<Left, AnotherRight>> function = null;

        var action = () => { either.Bind(function); };

        action.ShouldThrow<ArgumentNullException>();
    }

    [Fact]
    public void Return_left_either_when_binding_with_a_function()
    {
        var either = Either<Left, Right>.Left(new Left());
        var wasExecuted = false;
        Func<Right, IEither<Left, AnotherRight>> function = _ =>
        {
            wasExecuted = true;
            return Either<Left, AnotherRight>.Right(new AnotherRight());
        };

        var result = either.Bind(function);

        result.ShouldBeOfType<Left<Left, AnotherRight>>();
        wasExecuted.ShouldBeFalse();
    }

    [Fact]
    public void Return_left_either_when_binding_with_null_value_without_invoking_function()
    {
        var either = new Left<Left, Right>(null);
        var wasExecuted = false;
        Func<Right, IEither<Left, AnotherRight>> function = _ =>
        {
            wasExecuted = true;
            return Either<Left, AnotherRight>.Right(new AnotherRight());
        };

        var result = either.Bind(function);

        result.ShouldBeOfType<Left<Left, AnotherRight>>();
        wasExecuted.ShouldBeFalse();
    }

    [Fact]
    public void Throw_exception_when_matching_an_error_either_with_a_function_is_null()
    {
        var either = Either<Left, Right>.Left(new Left());
        Func<Right, Thing> onRight = null;
        Func<Left, Thing> onLeft = null;

        var action = () => { either.Match(onRight, onLeft); };

        action.ShouldThrow<ArgumentNullException>();
    }

    [Fact]
    public void Match_a_left_either_with_a_function()
    {
        var either = Either<Left, Right>.Left(new Left());
        var wasExecuted = false;
        Func<Right, Thing> onRight = null;
        Func<Left, Thing> onLeft = _ =>
        {
            wasExecuted = true;
            return new Thing();
        };

        var result = either.Match(onRight, onLeft);

        result.ShouldBeOfType<Thing>();
        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public void Match_a_left_either_with_null_value()
    {
        var either = new Left<Left, Right>(null);
        var wasExecuted = false;
        Func<Left, Thing> onLeft = value =>
        {
            value.ShouldBeNull();
            wasExecuted = true;
            return new Thing();
        };

        var result = either.Match(null, onLeft);

        result.ShouldBeOfType<Thing>();
        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public async Task Throw_exception_when_matching_async_an_left_either_with_a_function_is_null()
    {
        var either = Either<Left, Right>.Left(new Left());
        Func<Right, Task<Thing>> onRight = null;
        Func<Left, Task<Thing>> onLeft = null;

        await Should.ThrowAsync<ArgumentNullException>(() => either.MatchAsync(onRight, onLeft));
    }

    [Fact]
    public async Task Match_async_an_left_either_with_a_function()
    {
        var either = Either<Left, Right>.Left(new Left());
        var wasExecuted = false;
        Func<Left, Task<Thing>> onLeft = async _ =>
        {
            await Task.Yield();
            wasExecuted = true;
            return new Thing();
        };

        var result = await either.MatchAsync(null, onLeft);

        result.ShouldBeOfType<Thing>();
        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public async Task Match_async_an_left_either_with_null_value()
    {
        var either = new Left<Left, Right>(null);
        var wasExecuted = false;
        Func<Left, Task<Thing>> onLeft = async value =>
        {
            await Task.Yield();
            value.ShouldBeNull();
            wasExecuted = true;
            return new Thing();
        };

        var result = await either.MatchAsync(null, onLeft);

        result.ShouldBeOfType<Thing>();
        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public void Invoke_action_when_calling_IfLeft_on_a_left_either()
    {
        var either = Either<Left, Right>.Left(new Left());
        var wasExecuted = false;

        either.IfLeft(() => { wasExecuted = true; });

        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public void Not_invoke_action_when_calling_IfRight_on_a_left_either()
    {
        var either = Either<Left, Right>.Left(new Left());
        var wasExecuted = false;

        either.IfRight(() => { wasExecuted = true; });

        wasExecuted.ShouldBeFalse();
    }

    [Fact]
    public void Throw_exception_when_calling_IfLeft_on_a_left_either_with_a_null_action()
    {
        var either = Either<Left, Right>.Left(new Left());
        Action action = null;

        var exception = Should.Throw<ArgumentNullException>(() => either.IfLeft(action));

        exception.ShouldNotBeNull();
    }

    [Fact]
    public void Throw_exception_when_calling_IfRight_on_a_left_either_with_a_null_action()
    {
        var either = Either<Left, Right>.Left(new Left());
        Action action = null;

        var exception = Should.Throw<ArgumentNullException>(() => either.IfRight(action));

        exception.ShouldNotBeNull();
    }

    [Fact]
    public void Invoke_action_when_calling_IfRight_on_a_right_either()
    {
        var either = Either<Left, Right>.Right(new Right());
        var wasExecuted = false;

        either.IfRight(() => { wasExecuted = true; });

        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public void Not_invoke_action_when_calling_IfLeft_on_a_right_either()
    {
        var either = Either<Left, Right>.Right(new Right());
        var wasExecuted = false;

        either.IfLeft(() => { wasExecuted = true; });

        wasExecuted.ShouldBeFalse();
    }

    [Fact]
    public void Throw_exception_when_calling_IfLeft_on_a_right_either_with_a_null_action()
    {
        var either = Either<Left, Right>.Right(new Right());
        Action action = null;

        var exception = Should.Throw<ArgumentNullException>(() => either.IfLeft(action));

        exception.ShouldNotBeNull();
    }

    [Fact]
    public void Throw_exception_when_calling_IfRight_on_a_right_either_with_a_null_action()
    {
        var either = Either<Left, Right>.Right(new Right());
        Action action = null;

        var exception = Should.Throw<ArgumentNullException>(() => either.IfRight(action));

        exception.ShouldNotBeNull();
    }

    [Fact]
    public async Task Invoke_async_action_when_calling_IfLeftAsync_on_a_left_either()
    {
        var either = Either<Left, Right>.Left(new Left());
        var wasExecuted = false;

        await either.IfLeftAsync(async () =>
        {
            await Task.Yield();
            wasExecuted = true;
        });

        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public async Task Not_invoke_async_action_when_calling_IfRightAsync_on_a_left_either()
    {
        var either = Either<Left, Right>.Left(new Left());
        var wasExecuted = false;

        await either.IfRightAsync(async () =>
        {
            await Task.Yield();
            wasExecuted = true;
        });

        wasExecuted.ShouldBeFalse();
    }

    [Fact]
    public async Task Throw_exception_when_calling_IfLeftAsync_on_a_left_either_with_a_null_action()
    {
        var either = Either<Left, Right>.Left(new Left());
        Func<Task> action = null;

        await Should.ThrowAsync<ArgumentNullException>(() => either.IfLeftAsync(action));
    }

    [Fact]
    public async Task Throw_exception_when_calling_IfRightAsync_on_a_left_either_with_a_null_action()
    {
        var either = Either<Left, Right>.Left(new Left());
        Func<Task> action = null;

        await Should.ThrowAsync<ArgumentNullException>(() => either.IfRightAsync(action));
    }

    [Fact]
    public async Task Invoke_async_action_when_calling_IfRightAsync_on_a_right_either()
    {
        var either = Either<Left, Right>.Right(new Right());
        var wasExecuted = false;

        await either.IfRightAsync(async () =>
        {
            await Task.Yield();
            wasExecuted = true;
        });

        wasExecuted.ShouldBeTrue();
    }

    [Fact]
    public async Task Not_invoke_async_action_when_calling_IfLeftAsync_on_a_right_either()
    {
        var either = Either<Left, Right>.Right(new Right());
        var wasExecuted = false;

        await either.IfLeftAsync(async () =>
        {
            await Task.Yield();
            wasExecuted = true;
        });

        wasExecuted.ShouldBeFalse();
    }

    [Fact]
    public async Task Throw_exception_when_calling_IfLeftAsync_on_a_right_either_with_a_null_action()
    {
        var either = Either<Left, Right>.Right(new Right());
        Func<Task> action = null;

        await Should.ThrowAsync<ArgumentNullException>(() => either.IfLeftAsync(action));
    }

    [Fact]
    public async Task Throw_exception_when_calling_IfRightAsync_on_a_right_either_with_a_null_action()
    {
        var either = Either<Left, Right>.Right(new Right());
        Func<Task> action = null;

        await Should.ThrowAsync<ArgumentNullException>(() => either.IfRightAsync(action));
    }

    internal class AnotherRight { }
    internal class Right { }
    internal class Left { }
    internal class Thing { }
}
