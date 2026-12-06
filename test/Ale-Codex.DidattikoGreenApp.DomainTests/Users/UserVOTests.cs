using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.ValueObjects;
using Ale_Codex.DidattikoGreen.SharedKernel;
using FluentAssertions;

namespace Ale_Codex.DidattikoGreenApp.DomainTests.Users
{
    public class UserVOTests
    {
        [Fact]
        public void Address_Create_WithValidParameters_ShouldTrimAndSucceed()
        {
            var result = Address.Create("  Via Garibaldi  ", " 42/A ", "  Rimini ", " 47921 ");

            result.IsSuccess.Should().BeTrue();
            result.Value.Street.Should().Be("Via Garibaldi");
            result.Value.CivicNumber.Should().Be("42/A");
            result.Value.City.Should().Be("Rimini");
            result.Value.CAP.Should().Be("47921");
            result.Value.ToString().Should().Be("Via Garibaldi 42/A, Rimini 47921");
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void Address_Create_WithInvalidStreet_ShouldFail(string? invalidStreet)
        {
            var result = Address.Create(invalidStreet!, "10", "Rimini", "47921");

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Address street");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void Address_Create_WithInvalidCivicNumber_ShouldFail(string? invalidCivic)
        {
            var result = Address.Create("Via Roma", invalidCivic!, "Rimini", "47921");

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Address civic number");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void Address_Create_WithInvalidCity_ShouldFail(string? invalidCity)
        {
            var result = Address.Create("Via Roma", "10", invalidCity!, "47921");

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Address city");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        [InlineData("1234")]
        [InlineData("123456")]
        [InlineData("4792A")]
        public void Address_Create_WithInvalidCap_ShouldFail(string? invalidCap)
        {
            var result = Address.Create("Via Roma", "10", "Rimini", invalidCap!);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Address CAP");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Theory]
        [InlineData("studente@unibo.it", "studente@unibo.it")]
        [InlineData("  mario.rossi@gmail.com  ", "mario.rossi@gmail.com")]
        public void Email_Create_WithValidEmail_ShouldTrimAndSucceed(string input, string expected)
        {
            var result = Email.Create(input);

            result.IsSuccess.Should().BeTrue();
            result.Value.Value.Should().Be(expected);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void Email_Create_WhenNullOrWhitespace_ShouldFail(string? invalidEmail)
        {
            var result = Email.Create(invalidEmail!);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Email creation");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Theory]
        [InlineData("not-an-email")]
        [InlineData("missing-domain@")]
        [InlineData("@missing-user.com")]
        public void Email_Create_WithInvalidFormat_ShouldFail(string invalidEmail)
        {
            var result = Email.Create(invalidEmail);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Email");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Theory]
        [InlineData("Mario", "Rossi", "Mario", "Rossi", "Mario Rossi")]
        [InlineData("  Gian Luca  ", "  De Santis  ", "Gian Luca", "De Santis", "Gian Luca De Santis")]
        [InlineData("Niccolò", "D'Annunzio", null, null, null)]
        public void FullName_Create_WithValidOrInvalidNames_ShouldBehaveAsExpected(
            string firstName,
            string lastName,
            string? expectedFirst,
            string? expectedLast,
            string? expectedFull)
        {
            var result = FullName.Create(firstName, lastName);

            if (expectedFull is not null)
            {
                result.IsSuccess.Should().BeTrue();
                result.Value.FirstName.Should().Be(expectedFirst);
                result.Value.LastName.Should().Be(expectedLast);
                result.Value.Value.Should().Be(expectedFull);
                result.Value.ToString().Should().Be(expectedFull);
            }
            else
            {
                result.IsFailure.Should().BeTrue();
            }
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void FullName_Create_WithEmptyFirstName_ShouldFail(string? invalidFirst)
        {
            var result = FullName.Create(invalidFirst!, "Rossi");

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Name");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void FullName_Create_WithEmptyLastName_ShouldFail(string? invalidLast)
        {
            var result = FullName.Create("Mario", invalidLast!);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Surname");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Theory]
        [InlineData("Mario123")]
        [InlineData("Mario@")]
        [InlineData("Mario  Rossi")]
        public void FullName_Create_WithInvalidFirstNameCharacters_ShouldFail(string invalidFirst)
        {
            var result = FullName.Create(invalidFirst, "Rossi");

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Name");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Theory]
        [InlineData("Rossi99")]
        [InlineData("Rossi!")]
        public void FullName_Create_WithInvalidLastNameCharacters_ShouldFail(string invalidLast)
        {
            var result = FullName.Create("Mario", invalidLast);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Surname");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Theory]
        [InlineData("3331234567", "3331234567", "+393331234567")]
        [InlineData("+39 333-123-4567", "3331234567", "+393331234567")]
        [InlineData("0039 0541 123456", "0541123456", "+390541123456")]
        public void PhoneNumber_Create_WithValidNumber_ShouldCleanAndFormatInternationalNumber(
            string input,
            string expectedClean,
            string expectedInternational)
        {
            var result = PhoneNumber.Create(input);

            result.IsSuccess.Should().BeTrue();
            result.Value.Value.Should().Be(expectedClean);
            result.Value.InternationalNumber.Should().Be(expectedInternational);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void PhoneNumber_Create_WhenNullOrWhitespace_ShouldFail(string? invalidNumber)
        {
            var result = PhoneNumber.Create(invalidNumber!);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Phone number creation");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Theory]
        [InlineData("12345678")]
        [InlineData("123456789012")]
        public void PhoneNumber_Create_WithInvalidLength_ShouldFail(string invalidNumber)
        {
            var result = PhoneNumber.Create(invalidNumber);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Phone number creation");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Theory]
        [InlineData("33312345AB")]
        [InlineData("33312345.6")]
        public void PhoneNumber_Create_WithNonDigitCharacters_ShouldFail(string invalidNumber)
        {
            var result = PhoneNumber.Create(invalidNumber);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Phone number creation");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }
    }
}
