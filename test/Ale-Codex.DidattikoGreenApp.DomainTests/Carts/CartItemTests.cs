using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Carts;
using Ale_Codex.DidattikoGreen.Domain.Shared;
using Ale_Codex.DidattikoGreen.SharedKernel;
using FluentAssertions;

namespace Ale_Codex.DidattikoGreenApp.DomainTests.Carts
{
    public class CartItemTests
    {
        private static Money ValidPrice(decimal amount = 15m) => Money.Create(amount).Value;
        private static ImageUrl ValidPhoto() => ImageUrl.Create("https://example.com/book.jpg").Value;
        private static EnvironmentalImpact ValidImpact() => EnvironmentalImpact.Create(2.5m, 100m).Value;

        [Fact]
        public void Create_WithValidParameters_ShouldTrimTitleAndSucceed()
        {
            var bookId = Guid.NewGuid();
            var sellerId = Guid.NewGuid();
            var price = ValidPrice(19.90m);
            var photo = ValidPhoto();
            var impact = ValidImpact();

            var result = CartItem.Create(bookId, sellerId, "  Informatica Base  ", price, photo, impact);

            result.IsSuccess.Should().BeTrue();
            result.Value.BookId.Should().Be(bookId);
            result.Value.SellerId.Should().Be(sellerId);
            result.Value.BookTitle.Should().Be("Informatica Base");
            result.Value.Price.Should().Be(price);
            result.Value.MainPhoto.Should().Be(photo);
            result.Value.Impact.Should().Be(impact);
        }

        [Fact]
        public void Create_WithEmptyBookId_ShouldFail()
        {
            var result = CartItem.Create(Guid.Empty, Guid.NewGuid(), "Titolo", ValidPrice(), ValidPhoto(), ValidImpact());

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("CartItem.BookId");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void Create_WithEmptySellerId_ShouldFail()
        {
            var result = CartItem.Create(Guid.NewGuid(), Guid.Empty, "Titolo", ValidPrice(), ValidPhoto(), ValidImpact());

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("CartItem.SellerId");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void Create_WithInvalidTitle_ShouldFail(string? invalidTitle)
        {
            var result = CartItem.Create(Guid.NewGuid(), Guid.NewGuid(), invalidTitle!, ValidPrice(), ValidPhoto(), ValidImpact());

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("CartItem.Title");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void Create_WithNullPrice_ShouldFail()
        {
            var result = CartItem.Create(Guid.NewGuid(), Guid.NewGuid(), "Titolo", null!, ValidPhoto(), ValidImpact());

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("CartItem.Price");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void Create_WithZeroPrice_ShouldFail()
        {
            var zeroPrice = Money.Create(0m).Value;

            var result = CartItem.Create(Guid.NewGuid(), Guid.NewGuid(), "Titolo", zeroPrice, ValidPhoto(), ValidImpact());

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("CartItem.Price");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void Create_WithNullMainPhoto_ShouldFail()
        {
            var result = CartItem.Create(Guid.NewGuid(), Guid.NewGuid(), "Titolo", ValidPrice(), null!, ValidImpact());

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("CartItem.MainPhoto");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void Create_WithNullEnvironmentalImpact_ShouldFail()
        {
            var result = CartItem.Create(Guid.NewGuid(), Guid.NewGuid(), "Titolo", ValidPrice(), ValidPhoto(), null!);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("CartItem.Impact");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }
    }
}
