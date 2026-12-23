using System;
using System.Threading.Tasks;

namespace Monad.Either;

public interface IEither<TLeft, TRight>
{
    IEither<TLeft, TOtherRight> Bind<TOtherRight>(Func<TRight, IEither<TLeft, TOtherRight>> function);
    Task<IEither<TLeft, TOtherRight>> BindAsync<TOtherRight>(Func<TRight, Task<IEither<TLeft, TOtherRight>>> function);
    TResult Match<TResult>(Func<TRight, TResult> onRight, Func<TLeft, TResult> onLeft);
    Task<TResult> MatchAsync<TResult>(Func<TRight, Task<TResult>> onRight, Func<TLeft, Task<TResult>> onLeft);
    void IfLeft(Action action);
    void IfRight(Action action);
    Task IfLeftAsync(Func<Task> action);
    Task IfRightAsync(Func<Task> action);
}
