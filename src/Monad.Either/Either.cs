using System;
using Monad.Shared;

namespace Monad.Either;

public sealed class Either<TLeft, TRight>
{
    private TRight right;
    private TLeft left;
    
    private Either(TRight right)
    {
        this.right = right;
    }
    
    private Either(TLeft left)
    {
        this.left = left;
    }
    
    public static Either<TLeft, TRight>  Right(TRight right)
    {
        return new Either<TLeft, TRight>(right);
    }
    
    public static Either<TLeft, TRight>  Left(TLeft left)
    {
        return new Either<TLeft, TRight>(left);
    }
    
    public Either<TLeft, TOtherRight> Bind<TOtherRight>(Func<TRight, Either<TLeft, TOtherRight>> onRight)
    {
        Checker.Null<ArgumentNullException>(onRight);
        if(right is null)
        {
            return Either<TLeft, TOtherRight>.Left(left);
        }
        return onRight(right);
    }

    public TResult Match<TResult>(Func<TRight,TResult> onRight, Func<TLeft,TResult> onLeft)
    {
        if (left is null)
        {
            Checker.Null<ArgumentNullException>(onRight);
            return onRight(right);
        }
        
        Checker.Null<ArgumentNullException>(onLeft);
        return onLeft(left);
    }
}