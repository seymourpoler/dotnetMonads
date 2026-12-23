using System;
using System.Threading.Tasks;
using Monad.Shared;

namespace Monad.Either;

public sealed class Left<TLeft, TRight>(TLeft left) : IEither<TLeft, TRight>
{
    public IEither<TLeft, TOtherRight> Bind<TOtherRight>(Func<TRight, IEither<TLeft, TOtherRight>> function)
    {
        Checker.Null<ArgumentNullException>(function);
        return new Left<TLeft, TOtherRight>(left);
    }

    public async Task<IEither<TLeft, TOtherRight>> BindAsync<TOtherRight>(Func<TRight, Task<IEither<TLeft, TOtherRight>>> function)
    {
        Checker.Null<ArgumentNullException>(function);
        return new Left<TLeft, TOtherRight>(left);
    }

    public TResult Match<TResult>(Func<TRight, TResult> onRight, Func<TLeft, TResult> onLeft)
    {
        Checker.Null<ArgumentNullException>(onLeft);
        return onLeft.Invoke(left);
    }

    public async Task<TResult> MatchAsync<TResult>(Func<TRight, Task<TResult>> onRight, Func<TLeft, Task<TResult>> onLeft)
    {
        Checker.Null<ArgumentNullException>(onLeft);
        return await onLeft.Invoke(left);
    }

    public void IfLeft(Action action)
    {
        Checker.Null<ArgumentNullException>(action);
        action.Invoke();
    }

    public void IfRight(Action action)
    {
        Checker.Null<ArgumentNullException>(action);
    }

    public async Task IfLeftAsync(Func<Task> action)
    {
        Checker.Null<ArgumentNullException>(action);
        await action.Invoke();
    }

    public async Task IfRightAsync(Func<Task> action)
    {
        Checker.Null<ArgumentNullException>(action);
        await Task.CompletedTask;
    }
}
