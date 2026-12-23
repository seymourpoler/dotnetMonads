using System;
using Monad.Shared;

namespace Monad.Either;

public sealed class Either<TLeft, TRight>
{
    public static IEither<TLeft, TRight> Right(TRight right)
    {
        Checker.Null<ArgumentNullException>(right);
        return new Right<TLeft, TRight>(right);
    }

    public static IEither<TLeft, TRight> Left(TLeft left)
    {
        Checker.Null<ArgumentNullException>(left);
        return new Left<TLeft, TRight>(left);
    }
}
