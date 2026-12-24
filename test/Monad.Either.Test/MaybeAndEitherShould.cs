using Monad.Maybe;
using Shouldly;
using Xunit;

namespace Monad.Either.Test;

public class MaybeAndEitherShould
{
    [Fact]
    public void Bind_either_right_to_maybe_just_and_return_right()
    {
        var right = new Right();

        var result = Either<Left, Right>.Right(right)
            .Bind(value => Maybe<Right>.Of(value).Match(
                onWithValue: maybeValue => Either<Left, Right>.Right(maybeValue),
                onWithoutValue: () => Either<Left, Right>.Left(new Left())));

        result.Match(
            onRight: value => { value.ShouldBeSameAs(right); return true; },
            onLeft: _ => false).ShouldBeTrue();
    }

    [Fact]
    public void Bind_either_right_to_maybe_none_and_return_left()
    {
        var result = Either<Left, Right>.Right(new Right())
            .Bind(_ => Maybe<Right>.Of(null).Match(
                onWithValue: maybeValue => Either<Left, Right>.Right(maybeValue),
                onWithoutValue: () => Either<Left, Right>.Left(new Left())));

        result.Match(
            onRight: _ => false,
            onLeft: left => { left.ShouldNotBeNull(); return true; }).ShouldBeTrue();
    }

    [Fact]
    public void Either_left_skips_maybe_and_returns_the_original_left()
    {
        var left = new Left();
        var wasExecuted = false;

        var result = Either<Left, Right>.Left(left)
            .Bind(value =>
            {
                wasExecuted = true;
                return Maybe<Right>.Of(value).Match(
                    onWithValue: maybeValue => Either<Left, Right>.Right(maybeValue),
                    onWithoutValue: () => Either<Left, Right>.Left(new Left()));
            });

        wasExecuted.ShouldBeFalse();
        result.Match(
            onRight: _ => false,
            onLeft: returnedLeft => { returnedLeft.ShouldBeSameAs(left); return true; }).ShouldBeTrue();
    }

    internal class Right { }
    internal class Left { }
}
