using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Shared;
using Ale_Codex.DidattikoGreen.Domain.Wallets.Events;
using Ale_Codex.DidattikoGreen.SharedKernel;

namespace Ale_Codex.DidattikoGreen.Domain.Wallets
{
    public class Wallet : AggregateRoot
    {
        private const decimal MinTransactionThreshold = 1m;
        public const decimal GreenTokenEuroValue = 0.01m; // 1 Green Token = 0.01 € (100 token = 1 €)

        public Guid UserId { get; init; }
        public Money AvailableBalance { get; private set; }
        public Money PendingBalance { get; private set; }
        public int GreenTokenAmount { get; private set; }
        public Money TotalBalance => AvailableBalance + PendingBalance;

        private Wallet() { }

        private Wallet(Guid userId) : base()
        {
            UserId = userId;
            AvailableBalance = Money.Create(0m).Value;
            PendingBalance = Money.Create(0m).Value;
            GreenTokenAmount = 0;
        }

        public static Result<Wallet> Create(Guid userId)
        {
            if (userId == Guid.Empty)
                return Result.Failure<Wallet>(Error.Validation("Wallet.UserId", "UserId cannot be empty."));

            return Result.Success(new Wallet(userId));
        }

        public Result Deposit(Money money)
        {
            if (money is null)
                return Result.Failure(Error.Validation("Wallet.Deposit", "Amount cannot be null."));

            if (money.Amount < MinTransactionThreshold)
                return Result.Failure(Error.Validation("Wallet.Deposit", $"Minimum deposit amount is {MinTransactionThreshold} €."));

            AvailableBalance += money;
            Raise(new BalanceDepositedEvent(UserId, money));
            return Result.Success();
        }

        public Result Withdraw(Money money)
        {
            if (money is null)
                return Result.Failure(Error.Validation("Wallet.Withdraw", "Amount cannot be null."));

            if (money.Amount > AvailableBalance.Amount)
                return Result.Failure(new Error("Wallet.Withdraw", "Insufficient available balance.", ErrorType.StatusConflict));

            AvailableBalance -= money;
            Raise(new BalanceWithdrawedEvent(UserId, money));
            return Result.Success();
        }

        public Result AddGreenTokens(int amount)
        {
            if (amount <= 0)
                return Result.Failure(Error.Validation("Wallet.GreenTokens", "Token amount to add must be greater than zero."));

            GreenTokenAmount += amount;
            Raise(new GreenTokensAddedEvent(UserId, amount));
            return Result.Success();
        }

        public Result RequestPayout(Money money, IBAN iban)
        {
            if (money is null)
                return Result.Failure(Error.Validation("Wallet.Payout", "Amount cannot be null."));

            if (iban is null)
                return Result.Failure(Error.Validation("Wallet.Payout", "IBAN cannot be null."));

            if (money.Amount < MinTransactionThreshold)
                return Result.Failure(Error.Validation("Wallet.Payout", $"Minimum payout amount is {MinTransactionThreshold} €."));

            if (AvailableBalance.Amount < money.Amount)
                return Result.Failure(new Error("Wallet.Payout", "Not enough available balance.", ErrorType.StatusConflict));

            AvailableBalance -= money;
            Raise(new WithdrawalRequestedEvent(UserId, money, iban));
            return Result.Success();
        }

        public Result AddPendingFunds(Money money)
        {
            if (money is null)
                return Result.Failure(Error.Validation("Wallet.AddPendingFunds", "Amount cannot be null."));

            PendingBalance += money;
            return Result.Success();
        }

        public Result ReleasePendingFunds(Money money)
        {
            if (money is null)
                return Result.Failure(Error.Validation("Wallet.ReleasePendingFunds", "Amount cannot be null."));

            if (money.Amount > PendingBalance.Amount)
                return Result.Failure(new Error("Wallet.ReleasePendingFunds", "Insufficient pending balance to release.", ErrorType.StatusConflict));

            PendingBalance -= money;
            AvailableBalance += money;
            return Result.Success();
        }

        public Result CancelPendingFunds(Money money)
        {
            if (money is null)
                return Result.Failure(Error.Validation("Wallet.CancelPendingFunds", "Amount cannot be null."));

            if (money.Amount > PendingBalance.Amount)
                return Result.Failure(new Error("Wallet.CancelPendingFunds", "Insufficient pending balance to cancel.", ErrorType.StatusConflict));

            PendingBalance -= money;
            return Result.Success();
        }
    }
}
