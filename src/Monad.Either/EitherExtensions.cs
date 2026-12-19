using System;
using System.Threading.Tasks;

namespace Monad.Either;

public static class EitherExtensions
{
    public static async Task<Either<TLeft, TRight>> ToAsync<TLeft, TRight>(this Either<TLeft, TRight> source)
    {
        return source;
    }

    public static Task<Either<TLeft, TRight>> ToAsync<TLeft, TRight>(this Task<Either<TLeft, TRight>> source)
    {
        return source;
    }

    public static async Task<Either<TLeft, TResult>> Select<TLeft, TRight, TResult>(
        this Task<Either<TLeft, TRight>> source,
        Func<TRight, TResult> selector)
    {
        var either = await source;
        return either.Match(
            onRight: right => Either<TLeft, TResult>.Right(selector.Invoke(right)),
            onLeft: left => Either<TLeft, TResult>.Left(left)
        );
    }

    public static async Task<Either<TLeft, TResult>> SelectMany<TLeft, TRight, TMiddle, TResult>(
        this Task<Either<TLeft, TRight>> source,
        Func<TRight, Task<Either<TLeft, TMiddle>>> bind,
        Func<TRight, TMiddle, TResult> project)
    {
        var either = await source;
        return await either.Match(
            onRight: async right =>
            {
                var next = await bind.Invoke(right);
                return next.Match(
                    onRight: middle => Either<TLeft, TResult>.Right(project.Invoke(right, middle)),
                    onLeft: left => Either<TLeft, TResult>.Left(left)
                );
            },
            onLeft: left => Task.FromResult(Either<TLeft, TResult>.Left(left))
        );
    }

    public static async Task<Either<TLeft, TResult>> SelectMany<TLeft, TRight, TMiddle, TResult>(
        this Task<Either<TLeft, TRight>> source,
        Func<TRight, Either<TLeft, TMiddle>> bind,
        Func<TRight, TMiddle, TResult> project)
    {
        var either = await source;
        return either.Match(
            onRight: right =>
            {
                var next = bind.Invoke(right);
                return next.Match(
                    onRight: middle => Either<TLeft, TResult>.Right(project(right, middle)),
                    onLeft: left => Either<TLeft, TResult>.Left(left)
                );
            },
            onLeft: left => Either<TLeft, TResult>.Left(left)
        );
    }
}

