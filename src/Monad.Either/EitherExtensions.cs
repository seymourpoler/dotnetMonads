using System;
using System.Threading.Tasks;
using Monad.Shared;

namespace Monad.Either;

public static class EitherExtensions
{
    public static async Task<Either<TLeft, TRight>> ToAsync<TLeft, TRight>(this Either<TLeft, TRight> either)
    {
        return either;
    }

    public static Task<Either<TLeft, TRight>> ToAsync<TLeft, TRight>(this Task<Either<TLeft, TRight>> either)
    {
        return either;
    }

    public static async Task<Either<TLeft, TResult>> Select<TLeft, TRight, TResult>(
        this Task<Either<TLeft, TRight>> either,
        Func<TRight, TResult> selector)
    {
        Checker.Null<ArgumentNullException>(selector);

        return (await either).Match(
            onRight: right => Either<TLeft, TResult>.Right(selector.Invoke(right)),
            onLeft: left => Either<TLeft, TResult>.Left(left)
        );
    }

    public static async Task<Either<TLeft, TResult>> SelectMany<TLeft, TRight, TMiddle, TResult>(
        this Task<Either<TLeft, TRight>> either,
        Func<TRight, Task<Either<TLeft, TMiddle>>> onLeft,
        Func<TRight, TMiddle, TResult> onRight)
    {
        Checker.Null<ArgumentNullException>(onLeft);
        Checker.Null<ArgumentNullException>(onRight);

        return await (await either).Match(
            onRight: async right =>
            {
                var next = await onLeft.Invoke(right);
                return next.Match(
                    onRight: middle => Either<TLeft, TResult>.Right(onRight.Invoke(right, middle)),
                    onLeft: left => Either<TLeft, TResult>.Left(left)
                );
            },
            onLeft: left => Task.FromResult(Either<TLeft, TResult>.Left(left))
        );
    }

    public static async Task<Either<TLeft, TResult>> SelectMany<TLeft, TRight, TMiddle, TResult>(
        this Task<Either<TLeft, TRight>> either,
        Func<TRight, Either<TLeft, TMiddle>> onLeft,
        Func<TRight, TMiddle, TResult> onRight)
    {
        Checker.Null<ArgumentNullException>(onLeft);
        Checker.Null<ArgumentNullException>(onRight);

        return (await either).Match(
            onRight: right =>
            {
                var next = onLeft.Invoke(right);
                return next.Match(
                    onRight: middle => Either<TLeft, TResult>.Right(onRight.Invoke(right, middle)),
                    onLeft: left => Either<TLeft, TResult>.Left(left)
                );
            },
            onLeft: left => Either<TLeft, TResult>.Left(left)
        );
    }
}

