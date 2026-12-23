using System;
using System.Threading.Tasks;
using Monad.Shared;

namespace Monad.Return;

public sealed class Error<TError, TSuccess>(TError error) : IReturn<TError, TSuccess>
{
    public IReturn<TError, TOtherSuccess> Bind<TOtherSuccess>(Func<TSuccess, IReturn<TError, TOtherSuccess>> function)
    {
        Checker.Null<ArgumentNullException>(function);
        return new Error<TError, TOtherSuccess>(error);
    }

    public async Task<IReturn<TError, TOtherSuccess>> BindAsync<TOtherSuccess>(
        Func<TSuccess, Task<IReturn<TError, TOtherSuccess>>> function)
    {
        Checker.Null<ArgumentNullException>(function);
        return new Error<TError, TOtherSuccess>(error);
    }

    public TResult Match<TResult>(Func<TSuccess, TResult> onSuccess, Func<TError, TResult> onError)
    {
        Checker.Null<ArgumentNullException>(onError);
        return onError.Invoke(error);
    }

    public async Task<TResult> MatchAsync<TResult>(Func<TSuccess, Task<TResult>> onSuccess, Func<TError, Task<TResult>> onError)
    {
        Checker.Null<ArgumentNullException>(onError);
        return await onError.Invoke(error);
    }

    public void IfError(Action action)
    {
        Checker.Null<ArgumentNullException>(action);
        action.Invoke();
    }

    public void IfSuccess(Action action)
    {
        Checker.Null<ArgumentNullException>(action);
    }

    public async Task IfErrorAsync(Func<Task> action)
    {
        Checker.Null<ArgumentNullException>(action);
        await action.Invoke();
    }

    public async Task IfSuccessAsync(Func<Task> action)
    {
        Checker.Null<ArgumentNullException>(action);
        await Task.CompletedTask;
    }
}
