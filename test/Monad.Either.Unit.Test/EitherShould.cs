using System;
using Shouldly;
using Xunit;

namespace Monad.Either.Unit.Test;

public class EitherShould
{
    [Fact]
    public void Create_a_right_either()
    {
        var result = Either<Left, Right>.Right(new Right());
        
        result.ShouldBeOfType<Either<Left, Right>>();
    }
    
    [Fact]
    public void Throw_exception_when_binding_a_right_either_with_a_function_is_null()
    {
        var rightEither = Either<Left, Right>.Right(new Right());
        Func<Right, Either<Left, OtherRight>> onRight = null;
        
        var action = () => { rightEither.Bind(onRight); };

        action.ShouldThrow<ArgumentNullException>();
    }
    
    [Fact]
    public void Return_other_right_either_when_binding_with_a_function()
    {
        var rightEither = Either<Left, Right>.Right(new Right());
        var wasExecuted = false;
        Func<Right, Either<Left, OtherRight>> onRight = _ =>
        {
            wasExecuted = true;
            return Either<Left, OtherRight>.Right(new OtherRight());
        };

        var result = rightEither.Bind(onRight);

        result.ShouldBeOfType<Either<Left, OtherRight>>();
        wasExecuted.ShouldBeTrue();
    }
    
    [Fact]
    public void Throw_exception_when_matching_a_right_either_with_a_function_is_null()
    {
        var rightEither = Either<Left, Right>.Right(new Right());
        Func<Right, Thing> onRight = null;
        Func<Left, Thing> onLeft = _ => new Thing();
        
        var action = () => { rightEither.Match(onRight, onLeft); };

        action.ShouldThrow<ArgumentNullException>();
    }
    
    [Fact]
    public void Match_a_right_either_with_a_function()
    {
        var rightEither = Either<Left, Right>.Right(new Right());
        var wasExecuted = false;
        Func<Right, Thing> onRight = _ =>
        {
            wasExecuted = true;
            return new Thing();
        };
        
        var result = rightEither.Match(onRight, null);

        result.ShouldBeOfType<Thing>();
        wasExecuted.ShouldBeTrue();
    }
    
    [Fact]
    public void Create_an_left_either()
    {
        var result = Either<Left, Right>.Left(new Left());
        
        result.ShouldBeOfType<Either<Left, Right>>();
    }
    
    [Fact]
    public void Throw_exception_when_binding_an_left_either_with_a_function_is_null()
    {
        var leftEither = Either<Left, Right>.Left(new Left());
        Func<Right, Either<Left, OtherRight>> onLeft = null;
        
        var action = () => { leftEither.Bind(onLeft); };

        action.ShouldThrow<ArgumentNullException>();
    }
    
    [Fact]
    public void Return_left_either_when_binding_with_a_function()
    {
        var leftEither = Either<Left, Right>.Left(new Left());
        var wasExecuted = false;
        Func<Right, Either<Left, OtherRight>> onLeft = _ =>
        {
            wasExecuted = true;
            return Either<Left, OtherRight>.Right(new OtherRight());
        };

        var result = leftEither.Bind(onLeft);

        result.ShouldBeOfType<Either<Left, OtherRight>>();
        wasExecuted.ShouldBeFalse();
    }
    
    [Fact]
    public void Throw_exception_when_matching_an_error_either_with_a_function_is_null()
    {
        var leftEither = Either<Left, Right>.Left(new Left());
        Func<Right, Thing> onRight = null;
        Func<Left, Thing> onLeft = null;
        
        var action = () => { leftEither.Match(onRight, onLeft); };

        action.ShouldThrow<ArgumentNullException>();
    }
    
    [Fact]
    public void Match_a_left_either_with_a_function()
    {
        var leftEither = Either<Left, Right>.Left(new Left());
        var wasExecuted = false;
        Func<Right, Thing> onRight = null;
        Func<Left, Thing> onLeft = _ =>
        {
            wasExecuted = true;
            return new Thing();
        };
        
        var result = leftEither.Match(onRight, onLeft);

        result.ShouldBeOfType<Thing>();
        wasExecuted.ShouldBeTrue();
    }
    
    internal class OtherRight {}
    internal class Right {}
    internal class Left {}
    internal class Thing{}
}