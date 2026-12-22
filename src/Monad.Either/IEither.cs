using System;

namespace Monad.Either;

public interface IEither<TLeft, TRight>
{
    IEither<TLeft, TOtherRight> Bind<TOtherRight>(Func<TRight, IEither<TLeft, TOtherRight>> function);
    TResult Match<TResult>(Func<TRight, TResult> onRight, Func<TLeft, TResult> onLeft);
    void IfLeft(Action action);
    void IfRight(Action action);
}
