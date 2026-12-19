using System;

namespace Monad.Either;

public interface IEither<TLeft, TRight>
{
    IEither<TLeft, TOtherRight> Bind<TOtherRight>(Func<TRight, IEither<TLeft, TOtherRight>> onRight);
    TResult Match<TResult>(Func<TRight, TResult> onRight, Func<TLeft, TResult> onLeft);
}
