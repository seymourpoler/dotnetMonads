using System;
using System.Threading.Tasks;
using Monad.Shared;

namespace Monad.Return;

public sealed class Success<TError, TSuccess>(TSuccess success) : IReturn<TError, TSuccess>
{
    public IReturn<TError, TOtherSuccess> Bind<TOtherSuccess>(Func<TSuccess, IReturn<TError, TOtherSuccess>> function)
    {
        Checker.Null<ArgumentNullException>(function);
        return function.Invoke(success);
    }

    public async Task<IReturn<TError, TOtherSuccess>> BindAsync<TOtherSuccess>(Func<TSuccess, Task<IReturn<TError, TOtherSuccess>>> function)
    {
        Checker.Null<ArgumentNullException>(function);
        return await function.Invoke(success);
    }

    public TResult Match<TResult>(Func<TSuccess, TResult> onSuccess, Func<TError, TResult> onError)
    {
        Checker.Null<ArgumentNullException>(onSuccess);
        return onSuccess.Invoke(success);
    }

    public async Task<TResult> MatchAsync<TResult>(Func<TSuccess, Task<TResult>> onSuccess, Func<TError, Task<TResult>> onError)
    {
        Checker.Null<ArgumentNullException>(onSuccess);
        return await onSuccess.Invoke(success);
    }

    public void IfError(Action action)
    {
        Checker.Null<ArgumentNullException>(action);
    }

    public void IfSuccess(Action action)
    {
        Checker.Null<ArgumentNullException>(action);
        action.Invoke();
    }

    public async Task IfErrorAsync(Func<Task> action)
    {
        Checker.Null<ArgumentNullException>(action);
        await Task.CompletedTask;
    }

    public async Task IfSuccessAsync(Func<Task> action)
    {
        Checker.Null<ArgumentNullException>(action);
        await action.Invoke();
    }
}
