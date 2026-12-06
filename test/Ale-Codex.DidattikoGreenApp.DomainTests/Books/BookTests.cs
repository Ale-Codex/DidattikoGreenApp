using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Books;
using Ale_Codex.DidattikoGreen.Domain.Books.Value_Objects;
using Ale_Codex.DidattikoGreen.Domain.Shared;
using Ale_Codex.DidattikoGreen.Domain.ValueObjects;
using Ale_Codex.DidattikoGreen.SharedKernel;
using FluentAssertions;

namespace Ale_Codex.DidattikoGreenApp.DomainTests.Books
{
    public class BookTests
    {
        private const string ValidIsbn = "9780306406157";

        private static Book CreateValidBook(Guid? sellerId = null, decimal price = 15m)
        {
            var actualSellerId = sellerId ?? Guid.NewGuid();
            var subject = Subject.Create("Matematica").Value;
            var isbn = ISBN.Create(ValidIsbn).Value;
            var money = Money.Create(price).Value;
            var photo = ImageUrl.Create("https://example.com/book.jpg").Value;
            var impact = EnvironmentalImpact.Create(2.5m, 100m).Value;

            return Book.Create(
                "Analisi Matematica 1",
                actualSellerId,
                subject,
                isbn,
                5,
                2022,
                money,
                BookStatus.LikeNew,
                photo,
                impact).Value;
        }

        private static BookReview CreateValidReview(Guid? customerId = null, int rating = 5)
        {
            var actualCustomerId = customerId ?? Guid.NewGuid();
            var fullName = FullName.Create("Mario", "Rossi").Value;
            return BookReview.Create(actualCustomerId, fullName, rating).Value;
        }

        [Fact]
        public void Create_WithValidParameters_ShouldSucceedAndSetDefaultStates()
        {
            var sellerId = Guid.NewGuid();
            var book = CreateValidBook(sellerId, 18.50m);

            book.Should().NotBeNull();
            book.Title.Should().Be("Analisi Matematica 1");
            book.SellerId.Should().Be(sellerId);
            book.Price.Amount.Should().Be(18.50m);
            book.IsAvailable.Should().BeTrue();
            book.IsSold.Should().BeFalse();
            book.RatingsNumber.Should().Be(0);
            book.AverageRating.Should().Be(0.0);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void Create_WithInvalidTitle_ShouldFail(string? invalidTitle)
        {
            var result = Book.Create(
                invalidTitle!,
                Guid.NewGuid(),
                Subject.Create("Storia").Value,
                ISBN.Create(ValidIsbn).Value,
                3,
                2021,
                Money.Create(10m).Value,
                BookStatus.LikeNew,
                ImageUrl.Create("https://example.com/book.jpg").Value,
                EnvironmentalImpact.Create(2.5m, 100m).Value);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Book.Title");
        }

        [Theory]
        [InlineData(0)]
        [InlineData(6)]
        public void Create_WithInvalidSchoolYear_ShouldFail(int invalidYear)
        {
            var result = Book.Create(
                "Storia Contemporanea",
                Guid.NewGuid(),
                Subject.Create("Storia").Value,
                ISBN.Create(ValidIsbn).Value,
                invalidYear,
                2021,
                Money.Create(10m).Value,
                BookStatus.LikeNew,
                ImageUrl.Create("https://example.com/book.jpg").Value,
                EnvironmentalImpact.Create(2.5m, 100m).Value);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Book.SchoolYear");
        }

        [Theory]
        [InlineData(1999)]
        [InlineData(2099)]
        public void Create_WithInvalidPublicationYear_ShouldFail(int invalidPublYear)
        {
            var result = Book.Create(
                "Storia Contemporanea",
                Guid.NewGuid(),
                Subject.Create("Storia").Value,
                ISBN.Create(ValidIsbn).Value,
                3,
                invalidPublYear,
                Money.Create(10m).Value,
                BookStatus.LikeNew,
                ImageUrl.Create("https://example.com/book.jpg").Value,
                EnvironmentalImpact.Create(2.5m, 100m).Value);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Book.PublicationYear");
        }

        [Fact]
        public void AddReview_WithValidReview_ShouldUpdateRatingsAndAverage()
        {
            var book = CreateValidBook();
            var review1 = CreateValidReview(rating: 5);
            var review2 = CreateValidReview(rating: 3);

            book.AddReview(review1).IsSuccess.Should().BeTrue();
            book.AddReview(review2).IsSuccess.Should().BeTrue();

            book.RatingsNumber.Should().Be(2);
            book.AverageRating.Should().Be(4.0);
        }

        [Fact]
        public void AddReview_BySeller_ShouldFailWithSelfReviewError()
        {
            var sellerId = Guid.NewGuid();
            var book = CreateValidBook(sellerId);
            var selfReview = CreateValidReview(customerId: sellerId, rating: 5);

            var result = book.AddReview(selfReview);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Review.SelfReview");
        }

        [Fact]
        public void AddReview_DuplicateBySameCustomer_ShouldFail()
        {
            var customerId = Guid.NewGuid();
            var book = CreateValidBook();

            book.AddReview(CreateValidReview(customerId, 5)).IsSuccess.Should().BeTrue();
            var secondResult = book.AddReview(CreateValidReview(customerId, 4));

            secondResult.IsFailure.Should().BeTrue();
            secondResult.Error.Code.Should().Be("Review.Duplicate");
            book.RatingsNumber.Should().Be(1);
        }

        [Fact]
        public void RemoveReview_WhenExisting_ShouldRemoveAndRecalculateAverage()
        {
            var customerId = Guid.NewGuid();
            var book = CreateValidBook();
            book.AddReview(CreateValidReview(customerId, 4));

            var result = book.RemoveReview(customerId);

            result.IsSuccess.Should().BeTrue();
            book.RatingsNumber.Should().Be(0);
            book.AverageRating.Should().Be(0.0);
        }

        [Fact]
        public void UpdatePrice_BySellerWhenNotSold_ShouldSucceed()
        {
            var sellerId = Guid.NewGuid();
            var book = CreateValidBook(sellerId, 15m);
            var newPrice = Money.Create(12m).Value;

            var result = book.UpdatePrice(newPrice, sellerId);

            result.IsSuccess.Should().BeTrue();
            book.Price.Amount.Should().Be(12m);
        }

        [Fact]
        public void UpdatePrice_ByDifferentUser_ShouldFailWithPermissionDenied()
        {
            var sellerId = Guid.NewGuid();
            var book = CreateValidBook(sellerId, 15m);

            var result = book.UpdatePrice(Money.Create(10m).Value, Guid.NewGuid());

            result.IsFailure.Should().BeTrue();
            result.Error.Type.Should().Be(ErrorType.PermissionDenied);
            book.Price.Amount.Should().Be(15m);
        }

        [Fact]
        public void MarkAsSold_WhenAvailable_ShouldSetIsSoldTrueAndIsAvailableFalse()
        {
            var book = CreateValidBook();

            var result = book.MarkAsSold();

            result.IsSuccess.Should().BeTrue();
            book.IsSold.Should().BeTrue();
            book.IsAvailable.Should().BeFalse();
        }

        [Fact]
        public void MarkAsSold_WhenAlreadySold_ShouldFail()
        {
            var book = CreateValidBook();
            book.MarkAsSold();

            var result = book.MarkAsSold();

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Book.Availability");
        }

        [Fact]
        public void ModificationsAfterSold_ShouldAllFailWithStatusConflict()
        {
            var sellerId = Guid.NewGuid();
            var book = CreateValidBook(sellerId, 15m);
            book.MarkAsSold();

            book.RestoreInMarket(sellerId).IsFailure.Should().BeTrue();
            book.RemoveFromMarket(sellerId).IsFailure.Should().BeTrue();
            book.UpdatePrice(Money.Create(20m).Value, sellerId).IsFailure.Should().BeTrue();
            book.UpdateStatus(BookStatus.LikeNew, sellerId).IsFailure.Should().BeTrue();
            book.ChangePhoto(sellerId, ImageUrl.Create("https://example.com/new.jpg").Value).IsFailure.Should().BeTrue();
        }

        [Fact]
        public void RemoveAndRestoreInMarket_WhenNotSold_ShouldToggleAvailability()
        {
            var sellerId = Guid.NewGuid();
            var book = CreateValidBook(sellerId);

            book.RemoveFromMarket(sellerId).IsSuccess.Should().BeTrue();
            book.IsAvailable.Should().BeFalse();
            book.IsSold.Should().BeFalse();

            book.RestoreInMarket(sellerId).IsSuccess.Should().BeTrue();
            book.IsAvailable.Should().BeTrue();
        }
    }
}
