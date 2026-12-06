using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Shared;
using Ale_Codex.DidattikoGreen.SharedKernel;
using FluentAssertions;

namespace Ale_Codex.DidattikoGreenApp.DomainTests.Shared
{
    public class IBANTests
    {
        [Theory]
        [InlineData("IT60X0542811101000000123456")]
        [InlineData("IT60 X054 2811 1010 0000 0123 456")]
        [InlineData("DE89370400440532013000")]
        [InlineData("NO9386011117947")]
        public void Create_WithValidIban_ShouldSucceed(string validIban)
        {
            var result = IBAN.Create(validIban);

            result.IsSuccess.Should().BeTrue();
            result.Value.Value.Should().Be(validIban);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void Create_WhenNullOrWhitespace_ShouldFail(string? invalidIban)
        {
            var result = IBAN.Create(invalidIban!);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("IBAN");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Theory]
        [InlineData("IT60-X0542811101000000123456")]
        [InlineData("IT60_X0542811101000000123456")]
        [InlineData("IT60@0542811101000000123456")]
        public void Create_WithSpecialCharacters_ShouldFail(string invalidIban)
        {
            var result = IBAN.Create(invalidIban);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("IBAN");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Theory]
        [InlineData("IT60X054281110")]
        [InlineData("IT60X0542811101000000123456789012345")]
        public void Create_WithInvalidLength_ShouldFail(string invalidIban)
        {
            var result = IBAN.Create(invalidIban);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("IBAN");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }
    }
}
