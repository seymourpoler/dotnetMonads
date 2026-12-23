using System;
using System.Threading.Tasks;

namespace Monad.Maybe;

public interface IMaybe<T>
{
    IMaybe<TResult> Bind<TResult>(Func<T, IMaybe<TResult>> function);
    Task<IMaybe<TResult>> BindAsync<TResult>(Func<T, Task<IMaybe<TResult>>> function);
    TResult Match<TResult>(Func<T, TResult> onWithValue, Func<TResult> onWithoutValue);
    Task<TResult> MatchAsync<TResult>(Func<T, Task<TResult>> onWithValue, Func<Task<TResult>> onWithoutValue);
}