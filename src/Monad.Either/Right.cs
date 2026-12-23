using System;
using System.Threading.Tasks;
using Monad.Shared;

namespace Monad.Either;

public sealed class Right<TLeft, TRight>(TRight right) : IEither<TLeft, TRight>
{
    public IEither<TLeft, TOtherRight> Bind<TOtherRight>(Func<TRight, IEither<TLeft, TOtherRight>> function)
    {
        Checker.Null<ArgumentNullException>(function);
        return function.Invoke(right);
    }

    public async Task<IEither<TLeft, TOtherRight>> BindAsync<TOtherRight>(Func<TRight, Task<IEither<TLeft, TOtherRight>>> function)
    {
        Checker.Null<ArgumentNullException>(function);
        return await function.Invoke(right);
    }

    public TResult Match<TResult>(Func<TRight, TResult> onRight, Func<TLeft, TResult> onLeft)
    {
        Checker.Null<ArgumentNullException>(onRight);
        return onRight.Invoke(right);
    }

    public async Task<TResult> MatchAsync<TResult>(Func<TRight, Task<TResult>> onRight, Func<TLeft, Task<TResult>> onLeft)
    {
        Checker.Null<ArgumentNullException>(onRight);
        return await onRight.Invoke(right);
    }

    public void IfLeft(Action action)
    {
        Checker.Null<ArgumentNullException>(action);
    }

    public void IfRight(Action action)
    {
        Checker.Null<ArgumentNullException>(action);
        action.Invoke();
    }

    public async Task IfLeftAsync(Func<Task> action)
    {
        Checker.Null<ArgumentNullException>(action);
        await Task.CompletedTask;
    }

    public async Task IfRightAsync(Func<Task> action)
    {
        Checker.Null<ArgumentNullException>(action);
        await action.Invoke();
    }
}
