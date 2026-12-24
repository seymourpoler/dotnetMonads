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

## LINQ query syntax

`Either` is represented by `IEither<TLeft, TRight>`, with `Left` and `Right` case implementations. It supports LINQ query syntax through the async extensions in `Monad.Either`. Start the query from a `Task<IEither<TLeft, TRight>>`; call `ToAsync()` to lift a synchronous `IEither` into a task (on an existing task it simply returns the same task):

```csharp
var result = await (
    from foundUser in FindUserAsync(user)
    from foundProduct in FindProductAsync(product)
    from purchase in Purchase.Create(foundUser, foundProduct).ToAsync()
    from saved in SavePurchaseAsync(() => savedPurchases++)
    from _ in PublishPurchaseCreated(product, purchase)
    select saved
);
```

Each `from` step receives the `Right` value from the previous step. If a step returns `Left`, the remaining steps are skipped and the `Left` value is propagated to the end of the query.

### Mixing synchronous and asynchronous steps

Steps can return either `IEither<TLeft, TRight>` or `Task<IEither<TLeft, TRight>>`:

```csharp
var result = await (
    from foundUser in FindUserAsync(user)
    from foundProduct in FindProductAsync(product)
    from purchase in Purchase.Create(foundUser, foundProduct)
    from saved in SavePurchaseAsync(() => savedPurchases++)
    select saved
);
```

A synchronous query can be used as well by calling `ToAsync()` on the first `IEither`:

```csharp
var result = await (
    from value in Either<Error, int>.Right(2).ToAsync()
    from next in Divide(value, 2)
    select next
);
```

### Projecting the Right value

Use `Select` to transform the `Right` value of an async `Either`:

```csharp
var result = await FindUserAsync(user).Select(foundUser => foundUser.Email);

result.Match(
    onRight: email => email == user.Email,
    onLeft: _ => false
);
```

# Combining monads

Monads can be composed. The examples below combine `Maybe` with `Return` and `Either` using classes for the different cases to make each path explicit.

## Maybe and Return

A `Return.Success` can feed a `Maybe`. A `Just` becomes a `Return.Success`:

```csharp
var result = Return<Error, int>.Success(2)
    .Bind(value => Maybe<int>.Of(value * 2).Match(
        onWithValue: doubled => Return<Error, int>.Success(doubled),
        onWithoutValue: () => Return<Error, int>.Error(new Error())));

result.Match(
    onSuccess: value => value == 4,
    onError: _ => false
);
```

If the `Maybe` is `None`, the same step produces a `Return.Error`:

```csharp
var result = Return<Error, int>.Success(2)
    .Bind(_ => Maybe<string>.Of(null).Match(
        onWithValue: _ => Return<Error, string>.Success("unexpected"),
        onWithoutValue: () => Return<Error, string>.Error(new Error())));
```

A `Return.Error` skips the `Maybe` step entirely and keeps the original error:

```csharp
var error = new Error();

var result = Return<Error, int>.Error(error)
    .Bind(value => Maybe<int>.Of(value).Match(
        onWithValue: maybeValue => Return<Error, int>.Success(maybeValue),
        onWithoutValue: () => Return<Error, int>.Error(new Error())));
```

## Maybe and Either

The same composition works with `Either`, using `Left` and `Right` classes. A `Right` can feed a `Maybe`, and a `Just` becomes a `Right`:

```csharp
var result = Either<Left, Right>.Right(new Right())
    .Bind(value => Maybe<Right>.Of(value).Match(
        onWithValue: maybeValue => Either<Left, Right>.Right(maybeValue),
        onWithoutValue: () => Either<Left, Right>.Left(new Left())));

result.Match(
    onRight: _ => true,
    onLeft: _ => false
);
```

If the `Maybe` is `None`, the step produces a `Left`:

```csharp
var result = Either<Left, Right>.Right(new Right())
    .Bind(_ => Maybe<Right>.Of(null).Match(
        onWithValue: maybeValue => Either<Left, Right>.Right(maybeValue),
        onWithoutValue: () => Either<Left, Right>.Left(new Left())));
```

A `Left` skips the `Maybe` step entirely and keeps the original left value:

```csharp
var left = new Left();

var result = Either<Left, Right>.Left(left)
    .Bind(value => Maybe<Right>.Of(value).Match(
        onWithValue: maybeValue => Either<Left, Right>.Right(maybeValue),
        onWithoutValue: () => Either<Left, Right>.Left(new Left())));
```

