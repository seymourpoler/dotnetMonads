using System;
using System.Threading.Tasks;
using Monad.Shared;

namespace Monad.Maybe;

public sealed record Just<T> : IMaybe<T>
{
    private T value;

    private Just(T value)
    {
        this.value = value;
    }

    public static IMaybe<T> Of(T value)
    {
        return new Just<T>(value);
    }

    public IMaybe<TResult> Bind<TResult>(Func<T, IMaybe<TResult>> function)
    {
        Checker.Null<ArgumentNullException>(function);
        return function.Invoke(value);
    }

    public async Task<IMaybe<TResult>> BindAsync<TResult>(Func<T, Task<IMaybe<TResult>>> function)
    {
        Checker.Null<ArgumentNullException>(function);
        return await function.Invoke(value);
    }

    public TResult Match<TResult>(Func<T, TResult> onWithValue, Func<TResult> onWithoutValue)
    {
        Checker.Null<ArgumentNullException>(onWithValue);
        return onWithValue.Invoke(value);
    }

    public async Task<TResult> MatchAsync<TResult>(Func<T, Task<TResult>> onWithValue, Func<Task<TResult>> onWithoutValue)
    {
        Checker.Null<ArgumentNullException>(onWithValue);
        return await onWithValue.Invoke(value);
    }
}
