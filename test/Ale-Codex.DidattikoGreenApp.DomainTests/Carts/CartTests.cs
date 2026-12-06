using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Carts;
using Ale_Codex.DidattikoGreen.Domain.Carts.Events;
using Ale_Codex.DidattikoGreen.Domain.Shared;
using Ale_Codex.DidattikoGreen.SharedKernel;
using FluentAssertions;

namespace Ale_Codex.DidattikoGreenApp.DomainTests.Carts
{
    public class CartTests
    {
        private static Money CreateMoney(decimal amount = 15m) => Money.Create(amount).Value;
        private static ImageUrl CreatePhoto() => ImageUrl.Create("https://example.com/book.jpg").Value;
        private static EnvironmentalImpact CreateImpact(decimal co2 = 2.5m, decimal water = 100m) =>
            EnvironmentalImpact.Create(co2, water).Value;

        [Fact]
        public void Create_WithValidUserId_ShouldSucceedAndInitializeEmptyCart()
        {
            var userId = Guid.NewGuid();

            var result = Cart.Create(userId);

            result.IsSuccess.Should().BeTrue();
            result.Value.UserId.Should().Be(userId);
            result.Value.Items.Should().BeEmpty();
            result.Value.TotalPrice.Amount.Should().Be(0m);
            result.Value.TotalImpact.Co2SavedKg.Should().Be(0m);
            result.Value.TotalImpact.WaterSavedLiters.Should().Be(0m);
        }

        [Fact]
        public void Create_WithEmptyUserId_ShouldFail()
        {
            var result = Cart.Create(Guid.Empty);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("UserId");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void AddItem_WithValidItem_ShouldAddItemUpdateTotalsAndRaiseEvent()
        {
            var userId = Guid.NewGuid();
            var cart = Cart.Create(userId).Value;
            var bookId = Guid.NewGuid();
            var sellerId = Guid.NewGuid();

            var result = cart.AddItem(
                bookId,
                sellerId,
                "Analisi Matematica 1",
                CreateMoney(18.50m),
                CreatePhoto(),
                CreateImpact(3.0m, 120m));

            result.IsSuccess.Should().BeTrue();
            cart.Items.Should().HaveCount(1);
            cart.TotalPrice.Amount.Should().Be(18.50m);
            cart.TotalImpact.Co2SavedKg.Should().Be(3.0m);
            cart.TotalImpact.WaterSavedLiters.Should().Be(120m);
            cart._domainEvents.Should().ContainSingle(e => e is BookAddedToCartEvent);
        }

        [Fact]
        public void AddItem_WithMultipleItems_ShouldAggregateTotalPriceAndTotalImpact()
        {
            var cart = Cart.Create(Guid.NewGuid()).Value;

            cart.AddItem(Guid.NewGuid(), Guid.NewGuid(), "Fisica 1", CreateMoney(12m), CreatePhoto(), CreateImpact(2.0m, 80m));
            cart.AddItem(Guid.NewGuid(), Guid.NewGuid(), "Chimica", CreateMoney(15.50m), CreatePhoto(), CreateImpact(1.5m, 50m));

            cart.Items.Should().HaveCount(2);
            cart.TotalPrice.Amount.Should().Be(27.50m);
            cart.TotalImpact.Co2SavedKg.Should().Be(3.5m);
            cart.TotalImpact.WaterSavedLiters.Should().Be(130m);
        }

        [Fact]
        public void AddItem_WhenSellerIsCartOwner_ShouldFailWithSelfPurchaseError()
        {
            var userId = Guid.NewGuid();
            var cart = Cart.Create(userId).Value;

            var result = cart.AddItem(
                Guid.NewGuid(),
                userId,
                "Mio Libro",
                CreateMoney(10m),
                CreatePhoto(),
                CreateImpact());

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("SelfPurchase");
            result.Error.Type.Should().Be(ErrorType.Validation);
            cart.Items.Should().BeEmpty();
        }

        [Fact]
        public void AddItem_WhenBookAlreadyInCart_ShouldFailWithDuplicateBookError()
        {
            var cart = Cart.Create(Guid.NewGuid()).Value;
            var bookId = Guid.NewGuid();
            var sellerId = Guid.NewGuid();

            cart.AddItem(bookId, sellerId, "Storia", CreateMoney(10m), CreatePhoto(), CreateImpact()).IsSuccess.Should().BeTrue();

            var secondResult = cart.AddItem(bookId, sellerId, "Storia", CreateMoney(10m), CreatePhoto(), CreateImpact());

            secondResult.IsFailure.Should().BeTrue();
            secondResult.Error.Code.Should().Be("DuplicateBook");
            secondResult.Error.Type.Should().Be(ErrorType.StatusConflict);
            cart.Items.Should().HaveCount(1);
        }

        [Fact]
        public void AddItem_WithNullMainPhoto_ShouldFail()
        {
            var cart = Cart.Create(Guid.NewGuid()).Value;

            var result = cart.AddItem(
                Guid.NewGuid(),
                Guid.NewGuid(),
                "Storia",
                CreateMoney(10m),
                null!,
                CreateImpact());

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("MainPhoto");
        }

        [Fact]
        public void RemoveItem_WhenBookExists_ShouldRemoveItemAndRaiseEvent()
        {
            var cart = Cart.Create(Guid.NewGuid()).Value;
            var bookId = Guid.NewGuid();
            cart.AddItem(bookId, Guid.NewGuid(), "Filosofia", CreateMoney(14m), CreatePhoto(), CreateImpact());

            var result = cart.RemoveItem(bookId);

            result.IsSuccess.Should().BeTrue();
            cart.Items.Should().BeEmpty();
            cart.TotalPrice.Amount.Should().Be(0m);
            cart._domainEvents.OfType<BookRemovedFromCartEvent>().Should().ContainSingle();
        }

        [Fact]
        public void RemoveItem_WhenBookNotFound_ShouldFailWithNotFound()
        {
            var cart = Cart.Create(Guid.NewGuid()).Value;

            var result = cart.RemoveItem(Guid.NewGuid());

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Book");
            result.Error.Type.Should().Be(ErrorType.NotFound);
        }

        [Fact]
        public void ClearCart_WhenCartHasItems_ShouldRemoveAllItemsAndResetTotals()
        {
            var cart = Cart.Create(Guid.NewGuid()).Value;
            cart.AddItem(Guid.NewGuid(), Guid.NewGuid(), "Libro 1", CreateMoney(10m), CreatePhoto(), CreateImpact());
            cart.AddItem(Guid.NewGuid(), Guid.NewGuid(), "Libro 2", CreateMoney(20m), CreatePhoto(), CreateImpact());

            var result = cart.ClearCart();

            result.IsSuccess.Should().BeTrue();
            cart.Items.Should().BeEmpty();
            cart.TotalPrice.Amount.Should().Be(0m);
            cart.TotalImpact.Co2SavedKg.Should().Be(0m);
        }
    }
}
