using System;
using System.Threading.Tasks;
using Monad.Shared;

namespace Monad.Maybe;

public sealed record None<T> : IMaybe<T>
{
    public static IMaybe<T> Of()
    {
        return new None<T>();
    }

    public IMaybe<TResult> Bind<TResult>(Func<T, IMaybe<TResult>> function)
    {
        Checker.Null<ArgumentNullException>(function);
        return None<TResult>.Of();
    }

    public async Task<IMaybe<TResult>> BindAsync<TResult>(Func<T, Task<IMaybe<TResult>>> function)
    {
        Checker.Null<ArgumentNullException>(function);
        return None<TResult>.Of();
    }

    public TResult Match<TResult>(Func<T, TResult> onWithValue, Func<TResult> onWithoutValue)
    {
        Checker.Null<ArgumentNullException>(onWithoutValue);
        return onWithoutValue.Invoke();
    }

    public async Task<TResult> MatchAsync<TResult>(Func<T, Task<TResult>> onWithValue, Func<Task<TResult>> onWithoutValue)
    {
        Checker.Null<ArgumentNullException>(onWithoutValue);
        return await onWithoutValue.Invoke();
    }
}
