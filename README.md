# Monads
[![CI](https://github.com/seymourpoler/dotnetMonads/actions/workflows/ci.yml/badge.svg)](https://github.com/seymourpoler/dotnetMonads/actions/workflows/ci.yml)

A simple implementation of monads in csharp, 

# Monad.Maybe
Create Monad from
```c#
	Maybe<string>.Of("Hello")
```
Return value or another element
```c#
	var result = Maybe<string>.Of("Hello")
		.Match(() => "bye", null);
```
Simple string tokenizer
```c#
	var result = Maybe<string>.Of("Hello")
		.Bind<List<string>> (y => y.Split(' ').ToList<string>())
		.Match(x => x, _ => new List<string>());
```
# Monad.Either
Create Monad from:
```csharp
Either<Left, Right>.Right(new Right());
Either<Left, Right>.Left(new Left());
```
Return value or another element
```csharp
return Either<Left, Right>.Right(new Right())
		.Match(
			onLeft: _ => Ko(),
			onRight: _ => Ok()
		);
```

