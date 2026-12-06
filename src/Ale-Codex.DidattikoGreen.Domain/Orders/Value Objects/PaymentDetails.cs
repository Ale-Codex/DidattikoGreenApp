using System;
using System.Collections.Generic;
using System.Text;

namespace Ale_Codex.DidattikoGreen.Domain.Orders.Value_Objects
{
    public enum PaymentMethod
    {
        CreditCard,
        Wallet,
        Hybrid,
        GreenTokensOnly
    }

    public record PaymentDetails
    {
        public PaymentMethod PaymentMethod { get; init; }
        public string Description { get; init; }
        public int GreenTokensUsed { get; init; }

        private PaymentDetails() { }
        private PaymentDetails(PaymentMethod paymentMethod, string description, int greenTokensUsed = 0)
        {
            PaymentMethod = paymentMethod;
            Description = description;
            GreenTokensUsed = greenTokensUsed;
        }

        public static PaymentDetails FromCreditCard(string displayName, int greenTokensUsed = 0) =>
            new(PaymentMethod.CreditCard,
                greenTokensUsed > 0
                    ? $"Paid from card: {displayName} (with {greenTokensUsed} Green Tokens discount)"
                    : $"Paid from card: {displayName}",
                greenTokensUsed);

        public static PaymentDetails FromWallet(int greenTokensUsed = 0) =>
            new(PaymentMethod.Wallet,
                greenTokensUsed > 0
                    ? $"Paid from internal wallet (with {greenTokensUsed} Green Tokens discount)"
                    : "Paid from internal wallet",
                greenTokensUsed);

        public static PaymentDetails FromHybridPayment(string displayName, int greenTokensUsed = 0) =>
            new(PaymentMethod.Hybrid,
                greenTokensUsed > 0
                    ? $"Paid with wallet and card: {displayName} (with {greenTokensUsed} Green Tokens discount)"
                    : $"Paid with wallet and card: {displayName}",
                greenTokensUsed);

        public static PaymentDetails FromGreenTokens(int greenTokensUsed) =>
            new(PaymentMethod.GreenTokensOnly, $"Paid entirely with {greenTokensUsed} Green Tokens", greenTokensUsed);
    }
}
