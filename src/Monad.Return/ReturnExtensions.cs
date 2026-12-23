using System;
using System.Threading.Tasks;
using Monad.Shared;

namespace Monad.Return;

public static class ReturnExtensions
{
    public static async Task<IReturn<TError, TSuccess>> ToAsync<TError, TSuccess>(this IReturn<TError, TSuccess> result)
    {
        return result;
    }

    public static Task<IReturn<TError, TSuccess>> ToAsync<TError, TSuccess>(this Task<IReturn<TError, TSuccess>> result)
    {
        return result;
    }

    public static async Task<IReturn<TError, TResult>> Select<TError, TSuccess, TResult>(
        this Task<IReturn<TError, TSuccess>> result,
        Func<TSuccess, TResult> selector)
    {
        Checker.Null<ArgumentNullException>(selector);

        return (await result).Match(
            onSuccess: success => Return<TError, TResult>.Success(selector.Invoke(success)),
            onError: error => Return<TError, TResult>.Error(error)
        );
    }

    public static async Task<IReturn<TError, TResult>> SelectMany<TError, TSuccess, TMiddle, TResult>(
        this Task<IReturn<TError, TSuccess>> result,
        Func<TSuccess, Task<IReturn<TError, TMiddle>>> onSuccess,
        Func<TSuccess, TMiddle, TResult> onResult)
    {
        Checker.Null<ArgumentNullException>(onSuccess);
        Checker.Null<ArgumentNullException>(onResult);

        return await (await result).Match(
            onSuccess: async success =>
            {
                return (await onSuccess.Invoke(success))
                    .Match(
                        onSuccess: middle => Return<TError, TResult>.Success(onResult.Invoke(success, middle)),
                        onError: error => Return<TError, TResult>.Error(error)
                    );
            },
            onError: error => Task.FromResult(Return<TError, TResult>.Error(error))
        );
    }

    public static async Task<IReturn<TError, TResult>> SelectMany<TError, TSuccess, TMiddle, TResult>(
        this Task<IReturn<TError, TSuccess>> result,
        Func<TSuccess, IReturn<TError, TMiddle>> onSuccess,
        Func<TSuccess, TMiddle, TResult> onResult)
    {
        Checker.Null<ArgumentNullException>(onSuccess);
        Checker.Null<ArgumentNullException>(onResult);

        return (await result).Match(
            onSuccess: success =>
            {
                return onSuccess.Invoke(success)
                    .Match(
                        onSuccess: middle => Return<TError, TResult>.Success(onResult.Invoke(success, middle)),
                        onError: error => Return<TError, TResult>.Error(error)
                    );
            },
            onError: error => Return<TError, TResult>.Error(error)
        );
    }
}
