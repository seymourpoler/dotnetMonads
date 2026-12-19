namespace Monad.Either;

public sealed class Either<TLeft, TRight>
{
    public static IEither<TLeft, TRight> Right(TRight right)
    {
        return new Right<TLeft, TRight>(right);
    }

    public static IEither<TLeft, TRight> Left(TLeft left)
    {
        return new Left<TLeft, TRight>(left);
    }
}
