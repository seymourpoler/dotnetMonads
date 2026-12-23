namespace Monad.Return;

public sealed class Return<TError, TSuccess>
{
    public static IReturn<TError, TSuccess> Success(TSuccess success)
    {
        return new Success<TError, TSuccess>(success);
    }

    public static IReturn<TError, TSuccess> Error(TError error)
    {
        return new Error<TError, TSuccess>(error);
    }
}
