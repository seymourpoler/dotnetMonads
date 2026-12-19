using System;
using Monad.Shared;

namespace Monad.Either;

public sealed class Right<TLeft, TRight>(TRight right) : IEither<TLeft, TRight>
{
    public IEither<TLeft, TOtherRight> Bind<TOtherRight>(Func<TRight, IEither<TLeft, TOtherRight>> onRight)
    {
        Checker.Null<ArgumentNullException>(onRight);
        return onRight.Invoke(right);
    }

    public TResult Match<TResult>(Func<TRight, TResult> onRight, Func<TLeft, TResult> onLeft)
    {
        Checker.Null<ArgumentNullException>(onRight);
        return onRight.Invoke(right);
    }
}
