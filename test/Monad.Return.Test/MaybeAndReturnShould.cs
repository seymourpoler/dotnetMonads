using Monad.Maybe;
using Shouldly;
using Xunit;

namespace Monad.Return.Test;

public class MaybeAndReturnShould
{
    [Fact]
    public void Bind_return_success_to_maybe_just_and_return_success()
    {
        var result = Return<Error, Success>.Success(new Success(2))
            .Bind(success => Maybe<int>.Of(success.Value * 2).Match(
                onWithValue: value => Return<Error, Success>.Success(new Success(value)),
                onWithoutValue: () => Return<Error, Success>.Error(new Error("maybe was none"))));

        result.Match(
            onSuccess: success => { success.Value.ShouldBe(4); return true; },
            onError: _ => false).ShouldBeTrue();
    }

    [Fact]
    public void Bind_return_success_to_maybe_none_and_return_error()
    {
        var result = Return<Error, Success>.Success(new Success(2))
            .Bind(_ => Maybe<string>.Of(null).Match(
                onWithValue: _ => Return<Error, Success>.Success(new Success(3)),
                onWithoutValue: () => Return<Error, Success>.Error(new Error("maybe was none"))));

        result.Match(
            onSuccess: _ => false,
            onError: error => { error.Message.ShouldBe("maybe was none"); return true; }).ShouldBeTrue();
    }

    [Fact]
    public void Return_error_skips_maybe_and_returns_the_original_error()
    {
        var wasExecuted = false;

        var result = Return<Error, Success>.Error(new Error("some error"))
            .Bind(success =>
            {
                wasExecuted = true;
                return Maybe<int>.Of(success.Value).Match(
                    onWithValue: maybeValue => Return<Error, Success>.Success(new Success(maybeValue)),
                    onWithoutValue: () => Return<Error, Success>.Error(new Error("maybe was none")));
            });

        wasExecuted.ShouldBeFalse();
        result.Match(
            onSuccess: _ => false,
            onError: error => { error.Message.ShouldBe("some error"); return true; }).ShouldBeTrue();
    }

    internal class Error(string message)
    {
        public string Message { get; private set; } = message;

    }

    internal class Success(int value)
    {
        public int Value { get; private set; } = value;
    }
}
