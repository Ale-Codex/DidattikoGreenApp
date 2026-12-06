using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Shared;
using Ale_Codex.DidattikoGreen.SharedKernel;
using FluentAssertions;

namespace Ale_Codex.DidattikoGreenApp.DomainTests.Shared
{
    public class MoneyTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(10.50)]
        [InlineData(999.99)]
        public void Create_WithZeroOrPositiveAmount_ShouldSucceed(decimal amount)
        {
            var result = Money.Create(amount);

            result.IsSuccess.Should().BeTrue();
            result.Value.Amount.Should().Be(amount);
        }

        [Theory]
        [InlineData(-0.01)]
        [InlineData(-100)]
        public void Create_WithNegativeAmount_ShouldFail(decimal negativeAmount)
        {
            var result = Money.Create(negativeAmount);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Money amount");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void AdditionOperator_ShouldReturnSumOfAmounts()
        {
            var a = Money.Create(12.50m).Value;
            var b = Money.Create(7.25m).Value;

            var result = a + b;

            result.Amount.Should().Be(19.75m);
        }

        [Fact]
        public void SubtractionOperator_ShouldReturnDifferenceOfAmounts()
        {
            var a = Money.Create(20.00m).Value;
            var b = Money.Create(5.50m).Value;

            var result = a - b;

            result.Amount.Should().Be(14.50m);
        }

        [Fact]
        public void MultiplicationOperator_ShouldMultiplyAmountByInteger()
        {
            var price = Money.Create(15.00m).Value;

            var result = price * 3;

            result.Amount.Should().Be(45.00m);
        }
    }
}
