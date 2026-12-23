using System;
using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace Monad.Return.Unit.Test;

public class ReturnLinqShould
{
    [Fact]
    public async Task Run_a_query_with_async_and_sync_steps()
    {
        var saved = 0;

        var result = await (
            from user in FindUserAsync()
            from product in FindProductAsync()
            from purchase in Create(user, product)
            from save in SaveAsync(() => saved++)
            from _ in PublishAsync(purchase)
            select save
        );

        result.Match(onSuccess: _ => true, onError: _ => false).ShouldBeTrue();
        saved.ShouldBe(1);
    }

    [Fact]
    public async Task Stop_a_query_when_a_step_returns_an_error()
    {
        var error = new Error { Message = "product not found" };
        var numberOfProducts = 0;
        var numberOfSaved = 0;

        var result = await (
            from user in FindUserAsync()
            from product in FindProductAsync(error, () => numberOfProducts++)
            from purchase in Create(user, product: null)
            from save in SaveAsync(() => numberOfSaved++)
            select save
        );

        result.Match(onSuccess: _ => false, onError: left => left == error).ShouldBeTrue();
        numberOfProducts.ShouldBe(1);
        numberOfSaved.ShouldBe(0);
    }

    [Fact]
    public async Task Select_a_value_from_an_async_return()
    {
        var result = await FindUserAsync().Select(user => user.Email);

        result.Match(onSuccess: email => email == "user@example.com", onError: _ => false).ShouldBeTrue();
    }

    private static async Task<IReturn<Error, User>> FindUserAsync()
    {
        await Task.Yield();
        return Return<Error, User>.Success(new User { Email = "user@example.com" });
    }

    private static async Task<IReturn<Error, Product>> FindProductAsync()
    {
        await Task.Yield();
        return Return<Error, Product>.Success(new Product { Name = "Product" });
    }

    private static async Task<IReturn<Error, Product>> FindProductAsync(Error error, Action onFind)
    {
        await Task.Yield();
        onFind.Invoke();
        return Return<Error, Product>.Error(error);
    }

    private static async Task<IReturn<Error, Saved>> SaveAsync(Action onSave)
    {
        await Task.Yield();
        onSave.Invoke();
        return Return<Error, Saved>.Success(new Saved());
    }

    private static IReturn<Error, Purchase> Create(User user, Product product)
    {
        if (product is null)
        {
            return Return<Error, Purchase>.Error(new Error { Message = "product is required" });
        }

        return Return<Error, Purchase>.Success(new Purchase(user, product));
    }

    private static async Task<IReturn<Error, Saved>> PublishAsync(Purchase purchase)
    {
        await Task.Yield();
        return Return<Error, Saved>.Success(new Saved());
    }

    private class Error
    {
        public string Message { get; set; }
    }

    private class User
    {
        public string Email { get; set; }
    }

    private class Product
    {
        public string Name { get; set; }
    }

    private class Purchase(User user, Product product)
    {
        public string Email { get; } = user.Email;
        public string ProductName { get; } = product.Name;
    }

    private class Saved { }
}
