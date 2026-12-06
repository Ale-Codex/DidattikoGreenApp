using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Books.Value_Objects;
using Ale_Codex.DidattikoGreen.Domain.ValueObjects;
using FluentAssertions;

namespace Ale_Codex.DidattikoGreenApp.DomainTests.Books
{
    public class BookVOTests
    {
        [Theory]
        [InlineData("9780306406157", "9780306406157")]
        [InlineData("978-0-306-40615-7", "9780306406157")]
        [InlineData(" 978 0 306 40615 7 ", "9780306406157")]
        [InlineData("0306406152", "0306406152")]
        [InlineData("0-8044-2957-X", "080442957X")]
        [InlineData("0-8044-2957-x", "080442957X")]
        public void ISBN_Create_WithValidCodes_ShouldNormalizeAndSucceed(string input, string expected)
        {
            var result = ISBN.Create(input);

            result.IsSuccess.Should().BeTrue();
            result.Value.Value.Should().Be(expected);
            result.Value.ToString().Should().Be(expected);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void ISBN_Create_WhenEmptyOrNull_ShouldFailWithEmptyError(string? invalidInput)
        {
            var result = ISBN.Create(invalidInput!);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("ISBN.Empty");
        }

        [Theory]
        [InlineData("12345")]
        [InlineData("978030640615712")]
        [InlineData("978030640615A")]
        [InlineData("030640615A")]
        public void ISBN_Create_WithInvalidLengthOrCharacters_ShouldFailWithInvalidFormat(string invalidInput)
        {
            var result = ISBN.Create(invalidInput);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("ISBN.InvalidFormat");
        }

        [Theory]
        [InlineData("9780306406150")]
        [InlineData("0306406159")]
        public void ISBN_Create_WithWrongCheckDigit_ShouldFailWithInvalidCheckDigit(string invalidInput)
        {
            var result = ISBN.Create(invalidInput);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("ISBN.InvalidCheckDigit");
        }

        [Theory]
        [InlineData("Matematica", "Matematica")]
        [InlineData("  Storia & Filosofia  ", "Storia & Filosofia")]
        [InlineData("Lingua Inglese 2", "Lingua Inglese 2")]
        [InlineData("Diritto ed Economia - Parte 1.", "Diritto ed Economia - Parte 1.")]
        [InlineData("Scienze dell'Alimentazione", "Scienze dell'Alimentazione")]
        public void Subject_Create_WithValidNames_ShouldTrimAndSucceed(string input, string expected)
        {
            var result = Subject.Create(input);

            result.IsSuccess.Should().BeTrue();
            result.Value.Value.Should().Be(expected);
            result.Value.ToString().Should().Be(expected);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void Subject_Create_WhenNullOrEmpty_ShouldFailWithEmptyError(string? invalidInput)
        {
            var result = Subject.Create(invalidInput!);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Subject.Empty");
        }

        [Theory]
        [InlineData("Matematica@123")]
        [InlineData("Fisica#1")]
        [InlineData("Chimica$")]
        [InlineData("<script>alert(1)</script>")]
        public void Subject_Create_WithForbiddenCharacters_ShouldFailWithInvalidFormat(string invalidInput)
        {
            var result = Subject.Create(invalidInput);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Subject.InvalidFormat");
        }

        [Theory]
        [InlineData(1)]
        [InlineData(3)]
        [InlineData(5)]
        public void BookReview_Create_WithValidParameters_ShouldSucceed(int validRating)
        {
            var customerId = Guid.NewGuid();
            var fullName = FullName.Create("Luca", "Bianchi").Value;

            var result = BookReview.Create(customerId, fullName, validRating);

            result.IsSuccess.Should().BeTrue();
            result.Value.CustomerId.Should().Be(customerId);
            result.Value.CustomerName.Should().Be(fullName);
            result.Value.Rating.Should().Be(validRating);
            result.Value.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        }

        [Fact]
        public void BookReview_Create_WithEmptyCustomerId_ShouldFail()
        {
            var fullName = FullName.Create("Luca", "Bianchi").Value;

            var result = BookReview.Create(Guid.Empty, fullName, 4);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Review.CustomerId");
        }

        [Fact]
        public void BookReview_Create_WithNullCustomerName_ShouldFail()
        {
            var result = BookReview.Create(Guid.NewGuid(), null!, 4);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Review.CustomerName");
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(6)]
        public void BookReview_Create_WithOutOfRangeRating_ShouldFail(int invalidRating)
        {
            var fullName = FullName.Create("Luca", "Bianchi").Value;

            var result = BookReview.Create(Guid.NewGuid(), fullName, invalidRating);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Review.InvalidRating");
        }
    }
}
