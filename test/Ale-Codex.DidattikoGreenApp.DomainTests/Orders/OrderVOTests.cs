using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Orders.Value_Objects;
using FluentAssertions;

namespace Ale_Codex.DidattikoGreenApp.DomainTests.Orders
{
    public class OrderVOTests
    {
        [Fact]
        public void FromCreditCard_WithoutGreenTokens_ShouldSetCorrectMethodAndDescription()
        {
            var details = PaymentDetails.FromCreditCard("Visa •••• 1234");

            details.PaymentMethod.Should().Be(PaymentMethod.CreditCard);
            details.GreenTokensUsed.Should().Be(0);
            details.Description.Should().Be("Paid from card: Visa •••• 1234");
        }

        [Fact]
        public void FromCreditCard_WithGreenTokens_ShouldIncludeTokenDiscountInDescription()
        {
            var details = PaymentDetails.FromCreditCard("Visa •••• 1234", 250);

            details.PaymentMethod.Should().Be(PaymentMethod.CreditCard);
            details.GreenTokensUsed.Should().Be(250);
            details.Description.Should().Be("Paid from card: Visa •••• 1234 (with 250 Green Tokens discount)");
        }

        [Fact]
        public void FromWallet_WithoutGreenTokens_ShouldSetCorrectMethodAndDescription()
        {
            var details = PaymentDetails.FromWallet();

            details.PaymentMethod.Should().Be(PaymentMethod.Wallet);
            details.GreenTokensUsed.Should().Be(0);
            details.Description.Should().Be("Paid from internal wallet");
        }

        [Fact]
        public void FromWallet_WithGreenTokens_ShouldIncludeTokenDiscountInDescription()
        {
            var details = PaymentDetails.FromWallet(400);

            details.PaymentMethod.Should().Be(PaymentMethod.Wallet);
            details.GreenTokensUsed.Should().Be(400);
            details.Description.Should().Be("Paid from internal wallet (with 400 Green Tokens discount)");
        }

        [Fact]
        public void FromHybridPayment_WithoutGreenTokens_ShouldSetCorrectMethodAndDescription()
        {
            var details = PaymentDetails.FromHybridPayment("Mastercard •••• 5678");

            details.PaymentMethod.Should().Be(PaymentMethod.Hybrid);
            details.GreenTokensUsed.Should().Be(0);
            details.Description.Should().Be("Paid with wallet and card: Mastercard •••• 5678");
        }

        [Fact]
        public void FromHybridPayment_WithGreenTokens_ShouldIncludeTokenDiscountInDescription()
        {
            var details = PaymentDetails.FromHybridPayment("Mastercard •••• 5678", 150);

            details.PaymentMethod.Should().Be(PaymentMethod.Hybrid);
            details.GreenTokensUsed.Should().Be(150);
            details.Description.Should().Be("Paid with wallet and card: Mastercard •••• 5678 (with 150 Green Tokens discount)");
        }

        [Fact]
        public void FromGreenTokens_ShouldSetGreenTokensOnlyMethodAndDescription()
        {
            var details = PaymentDetails.FromGreenTokens(1000);

            details.PaymentMethod.Should().Be(PaymentMethod.GreenTokensOnly);
            details.GreenTokensUsed.Should().Be(1000);
            details.Description.Should().Be("Paid entirely with 1000 Green Tokens");
        }
    }
}
