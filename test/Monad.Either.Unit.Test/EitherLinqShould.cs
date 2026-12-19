using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace Monad.Either.Unit.Test;

public class EitherLinqShould
{
    private readonly User user;
    private readonly Product product;
    private readonly EventBus bus;

    public EitherLinqShould()
    {
        user = new User { Email = "user@example.com", Price = 10 };
        product = new Product { Id = Guid.NewGuid(), Name = "Product", Price = 25 };
        bus = new EventBus();
    }

    [Fact]
    public async Task Run_a_query_with_async_either_steps()
    {
        var savedPurchases = 0;

        var result = await (
            from foundUser in FindUserAsync(user).ToAsync()
            from foundProduct in FindProductAsync(product).ToAsync()
            from purchase in Purchase.Create(foundUser, foundProduct).ToAsync()
            from saved in SavePurchaseAsync(() => savedPurchases++).ToAsync()
            from _ in PublishPurchaseCreated(foundProduct, purchase).ToAsync()
            select saved
        );

        result.Match(
            onRight: _ => true,
            onLeft: _ => false).ShouldBeTrue();
        savedPurchases.ShouldBe(1);
        bus.Published.Count.ShouldBe(1);
        bus.Published[0].Email.ShouldBe(user.Email);
        bus.Published[0].Name.ShouldBe(product.Name);
        bus.Published[0].Price.ShouldBe(product.Price);
    }

    [Fact]
    public async Task Stop_a_query_when_a_step_returns_left()
    {
        var error = new Error { Message = "product not found" };
        var numberOfProducts = 0;
        var numberOfsavedPurchases = 0;

        var result = await (
            from foundUser in FindUserAsync(user).ToAsync()
            from foundProduct in FindProductAsync(error, () => numberOfProducts++).ToAsync()
            from purchase in Purchase.Create(foundUser, product: null).ToAsync()
            from saved in SavePurchaseAsync(() => numberOfsavedPurchases++).ToAsync()
            from _ in PublishPurchaseCreated(product: null, purchase).ToAsync()
            select saved
        );

        result.Match(
            onRight: _ => false,
            onLeft: left => left == error).ShouldBeTrue();
        numberOfProducts.ShouldBe(1);
        numberOfsavedPurchases.ShouldBe(0);
        bus.Published.Count.ShouldBe(0);
    }

    [Fact]
    public async Task Run_a_query_mixing_async_and_sync_either_steps()
    {
        var savedPurchases = 0;

        var result = await (
            from foundUser in FindUserAsync(user)
            from foundProduct in FindProductAsync(product)
            from purchase in Purchase.Create(foundUser, foundProduct)
            from saved in SavePurchaseAsync(() => savedPurchases++)
            select saved
        );

        result.Match(
            onRight: _ => true,
            onLeft: _ => false).ShouldBeTrue();
        savedPurchases.ShouldBe(1);
    }

    [Fact]
    public async Task Select_a_value_from_an_async_either()
    {
        var result = await FindUserAsync(user).Select(foundUser => foundUser.Email);

        result.Match(
            onRight: email => { email.ShouldBe(user.Email); return true; },
            onLeft: _ => false).ShouldBeTrue();
    }

    private static async Task<Either<Error, User>> FindUserAsync(User user)
    {
        return Either<Error, User>.Right(user);
    }

    private static async Task<Either<Error, Product>> FindProductAsync(Product product)
    {
        return Either<Error, Product>.Right(product);
    }

    private static async Task<Either<Error, Product>> FindProductAsync(Error error, Action onLookup)
    {
        onLookup.Invoke();
        return Either<Error, Product>.Left(error);
    }

    private static async Task<Either<Error, Return>> SavePurchaseAsync(Action onSave)
    {
        onSave();
        return Either<Error, Return>.Right(Return.Default);
    }

    private async Task<Either<Error, Return>> PublishPurchaseCreated(Product product, Purchase purchase)
    {
        if (product is null)
        {
            return Either<Error, Return>.Left(new Error { Message = "missing product" });
        }

        bus.Published.Add(new PurchaseCreated
        {
            Email = purchase.Email,
            Name = product.Name,
            Price = purchase.Price,
            CreatedAtUtc = purchase.CreatedAtUtc
        });

        return Either<Error, Return>.Right(Return.Default);
    }

    private class Error
    {
        public string Message { get; set; }
    }

    private class User
    {
        public string Email { get; set; }
        public float Price { get; set; }
    }

    private class Product
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public float Price { get; set; }
    }

    private class Purchase
    {
        private Purchase(string email, Guid idProduct, float price)
        {
            Email = email;
            IdProduct = idProduct;
            Price = price;
            CreatedAtUtc = DateTime.UtcNow;
        }

        public string Email { get; }
        public Guid IdProduct { get; }
        public float Price { get; }
        public DateTime CreatedAtUtc { get; }

        public static Either<Error, Purchase> Create(User user, Product product)
        {
            if (product is null)
            {
                return Either<Error, Purchase>.Left(new Error { Message = "product is required" });
            }

            return Either<Error, Purchase>.Right(new Purchase(user.Email, product.Id, product.Price));
        }
    }

    private class PurchaseCreated
    {
        public string Email { get; set; }
        public string Name { get; set; }
        public float Price { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }

    private class EventBus
    {
        public List<PurchaseCreated> Published { get; } = new();
    }

    public interface Bus
    {
        Task PublishAsync<T>(T message);
    }
}
