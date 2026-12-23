using System;
using System.Threading.Tasks;

namespace Monad.Return;

public interface IReturn<TError, TSuccess>
{
    IReturn<TError, TOtherSuccess> Bind<TOtherSuccess>(Func<TSuccess, IReturn<TError, TOtherSuccess>> function);
    Task<IReturn<TError, TOtherSuccess>> BindAsync<TOtherSuccess>(Func<TSuccess, Task<IReturn<TError, TOtherSuccess>>> function);
    TResult Match<TResult>(Func<TSuccess, TResult> onSuccess, Func<TError, TResult> onError);
    Task<TResult> MatchAsync<TResult>(Func<TSuccess, Task<TResult>> onSuccess, Func<TError, Task<TResult>> onError);
    void IfError(Action action);
    void IfSuccess(Action action);
    Task IfErrorAsync(Func<Task> action);
    Task IfSuccessAsync(Func<Task> action);
}
