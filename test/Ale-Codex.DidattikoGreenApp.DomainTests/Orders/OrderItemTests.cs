using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Orders;
using Ale_Codex.DidattikoGreen.Domain.Shared;
using Ale_Codex.DidattikoGreen.SharedKernel;
using FluentAssertions;

namespace Ale_Codex.DidattikoGreenApp.DomainTests.Orders
{
    public class OrderItemTests
    {
        private static Money ValidPrice(decimal amount = 15m) => Money.Create(amount).Value;
        private static ImageUrl ValidPhoto() => ImageUrl.Create("https://example.com/book.jpg").Value;

        [Fact]
        public void Create_WithValidParameters_ShouldSucceed()
        {
            var bookId = Guid.NewGuid();
            var sellerId = Guid.NewGuid();
            var price = ValidPrice(22.50m);
            var photo = ValidPhoto();

            var result = OrderItem.Create(bookId, sellerId, "Chimica Organica", price, photo);

            result.IsSuccess.Should().BeTrue();
            result.Value.BookId.Should().Be(bookId);
            result.Value.SellerId.Should().Be(sellerId);
            result.Value.BookTitle.Should().Be("Chimica Organica");
            result.Value.Price.Should().Be(price);
            result.Value.MainPhoto.Should().Be(photo);
        }

        [Fact]
        public void Create_WithEmptyBookId_ShouldFail()
        {
            var result = OrderItem.Create(Guid.Empty, Guid.NewGuid(), "Titolo", ValidPrice(), ValidPhoto());

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("BookId");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void Create_WithEmptySellerId_ShouldFail()
        {
            var result = OrderItem.Create(Guid.NewGuid(), Guid.Empty, "Titolo", ValidPrice(), ValidPhoto());

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("SellerId");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void Create_WithInvalidBookTitle_ShouldFail(string? invalidTitle)
        {
            var result = OrderItem.Create(Guid.NewGuid(), Guid.NewGuid(), invalidTitle!, ValidPrice(), ValidPhoto());

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("BookTitle");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void Create_WithNullPrice_ShouldFail()
        {
            var result = OrderItem.Create(Guid.NewGuid(), Guid.NewGuid(), "Titolo", null!, ValidPhoto());

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("BookPrice");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void Create_WithZeroPrice_ShouldFail()
        {
            var zeroPrice = Money.Create(0m).Value;

            var result = OrderItem.Create(Guid.NewGuid(), Guid.NewGuid(), "Titolo", zeroPrice, ValidPhoto());

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("BookPrice");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void Create_WithNullMainPhoto_ShouldFail()
        {
            var result = OrderItem.Create(Guid.NewGuid(), Guid.NewGuid(), "Titolo", ValidPrice(), null!);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("MainPhoto");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }
    }
}
