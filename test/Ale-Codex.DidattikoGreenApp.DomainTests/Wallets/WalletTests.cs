using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Shared;
using Ale_Codex.DidattikoGreen.Domain.Wallets;
using Ale_Codex.DidattikoGreen.Domain.Wallets.Events;
using Ale_Codex.DidattikoGreen.SharedKernel;
using FluentAssertions;

namespace Ale_Codex.DidattikoGreenApp.DomainTests.Wallets
{
    public class WalletTests
    {
        private static Money ValidMoney(decimal amount) => Money.Create(amount).Value;
        private static IBAN ValidIban() => IBAN.Create("IT60X0542811101000000123456").Value;

        [Fact]
        public void Create_WithValidUserId_ShouldInitializeZeroBalancesAndTokens()
        {
            var userId = Guid.NewGuid();

            var result = Wallet.Create(userId);

            result.IsSuccess.Should().BeTrue();
            result.Value.UserId.Should().Be(userId);
            result.Value.AvailableBalance.Amount.Should().Be(0m);
            result.Value.PendingBalance.Amount.Should().Be(0m);
            result.Value.TotalBalance.Amount.Should().Be(0m);
            result.Value.GreenTokenAmount.Should().Be(0);
        }

        [Fact]
        public void Create_WithEmptyUserId_ShouldFail()
        {
            var result = Wallet.Create(Guid.Empty);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Wallet.UserId");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void Deposit_WithValidAmount_ShouldIncreaseAvailableBalanceAndRaiseEvent()
        {
            var wallet = Wallet.Create(Guid.NewGuid()).Value;

            var result = wallet.Deposit(ValidMoney(25.50m));

            result.IsSuccess.Should().BeTrue();
            wallet.AvailableBalance.Amount.Should().Be(25.50m);
            wallet.TotalBalance.Amount.Should().Be(25.50m);
            wallet._domainEvents.Should().ContainSingle(e => e is BalanceDepositedEvent);
        }

        [Fact]
        public void Deposit_WithNullMoney_ShouldFail()
        {
            var wallet = Wallet.Create(Guid.NewGuid()).Value;

            var result = wallet.Deposit(null!);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Wallet.Deposit");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void Deposit_BelowMinimumThreshold_ShouldFail()
        {
            var wallet = Wallet.Create(Guid.NewGuid()).Value;

            var result = wallet.Deposit(ValidMoney(0.99m));

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Wallet.Deposit");
            result.Error.Type.Should().Be(ErrorType.Validation);
            wallet.AvailableBalance.Amount.Should().Be(0m);
        }

        [Fact]
        public void Withdraw_WithSufficientAvailableBalance_ShouldDeductAndRaiseEvent()
        {
            var wallet = Wallet.Create(Guid.NewGuid()).Value;
            wallet.Deposit(ValidMoney(30m));

            var result = wallet.Withdraw(ValidMoney(12.50m));

            result.IsSuccess.Should().BeTrue();
            wallet.AvailableBalance.Amount.Should().Be(17.50m);
            wallet._domainEvents.OfType<BalanceWithdrawedEvent>().Should().ContainSingle();
        }

        [Fact]
        public void Withdraw_WithNullMoney_ShouldFail()
        {
            var wallet = Wallet.Create(Guid.NewGuid()).Value;

            var result = wallet.Withdraw(null!);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Wallet.Withdraw");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void Withdraw_WhenExceedingAvailableBalance_ShouldFailWithStatusConflict()
        {
            var wallet = Wallet.Create(Guid.NewGuid()).Value;
            wallet.Deposit(ValidMoney(10m));

            var result = wallet.Withdraw(ValidMoney(15m));

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Wallet.Withdraw");
            result.Error.Type.Should().Be(ErrorType.StatusConflict);
            wallet.AvailableBalance.Amount.Should().Be(10m);
        }

        [Fact]
        public void AddGreenTokens_WithPositiveAmount_ShouldIncreaseTokensAndRaiseEvent()
        {
            var wallet = Wallet.Create(Guid.NewGuid()).Value;

            var result = wallet.AddGreenTokens(150);

            result.IsSuccess.Should().BeTrue();
            wallet.GreenTokenAmount.Should().Be(150);
            wallet._domainEvents.Should().ContainSingle(e => e is GreenTokensAddedEvent);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void AddGreenTokens_WithZeroOrNegativeAmount_ShouldFail(int invalidAmount)
        {
            var wallet = Wallet.Create(Guid.NewGuid()).Value;

            var result = wallet.AddGreenTokens(invalidAmount);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Wallet.GreenTokens");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void RequestPayout_WithValidParameters_ShouldDeductAvailableBalanceAndRaiseEvent()
        {
            var wallet = Wallet.Create(Guid.NewGuid()).Value;
            wallet.Deposit(ValidMoney(50m));

            var result = wallet.RequestPayout(ValidMoney(20m), ValidIban());

            result.IsSuccess.Should().BeTrue();
            wallet.AvailableBalance.Amount.Should().Be(30m);
            wallet._domainEvents.OfType<WithdrawalRequestedEvent>().Should().ContainSingle();
        }

        [Fact]
        public void RequestPayout_WithNullMoneyOrNullIban_ShouldFail()
        {
            var wallet = Wallet.Create(Guid.NewGuid()).Value;
            wallet.Deposit(ValidMoney(50m));

            var nullMoneyResult = wallet.RequestPayout(null!, ValidIban());
            var nullIbanResult = wallet.RequestPayout(ValidMoney(10m), null!);

            nullMoneyResult.IsFailure.Should().BeTrue();
            nullMoneyResult.Error.Code.Should().Be("Wallet.Payout");
            nullIbanResult.IsFailure.Should().BeTrue();
            nullIbanResult.Error.Code.Should().Be("Wallet.Payout");
        }

        [Fact]
        public void RequestPayout_BelowMinimumThreshold_ShouldFail()
        {
            var wallet = Wallet.Create(Guid.NewGuid()).Value;
            wallet.Deposit(ValidMoney(10m));

            var result = wallet.RequestPayout(ValidMoney(0.50m), ValidIban());

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Wallet.Payout");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void RequestPayout_WhenInsufficientBalance_ShouldFailWithStatusConflict()
        {
            var wallet = Wallet.Create(Guid.NewGuid()).Value;
            wallet.Deposit(ValidMoney(10m));

            var result = wallet.RequestPayout(ValidMoney(25m), ValidIban());

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Wallet.Payout");
            result.Error.Type.Should().Be(ErrorType.StatusConflict);
            wallet.AvailableBalance.Amount.Should().Be(10m);
        }

        [Fact]
        public void PendingFundsLifecycle_AddAndRelease_ShouldMoveFundsToAvailableBalance()
        {
            var wallet = Wallet.Create(Guid.NewGuid()).Value;

            wallet.AddPendingFunds(ValidMoney(40m)).IsSuccess.Should().BeTrue();
            wallet.PendingBalance.Amount.Should().Be(40m);
            wallet.AvailableBalance.Amount.Should().Be(0m);
            wallet.TotalBalance.Amount.Should().Be(40m);

            wallet.ReleasePendingFunds(ValidMoney(25m)).IsSuccess.Should().BeTrue();
            wallet.PendingBalance.Amount.Should().Be(15m);
            wallet.AvailableBalance.Amount.Should().Be(25m);
            wallet.TotalBalance.Amount.Should().Be(40m);
        }

        [Fact]
        public void CancelPendingFunds_WhenSufficientPendingBalance_ShouldDeductFromPendingOnly()
        {
            var wallet = Wallet.Create(Guid.NewGuid()).Value;
            wallet.AddPendingFunds(ValidMoney(30m));

            var result = wallet.CancelPendingFunds(ValidMoney(10m));

            result.IsSuccess.Should().BeTrue();
            wallet.PendingBalance.Amount.Should().Be(20m);
            wallet.AvailableBalance.Amount.Should().Be(0m);
            wallet.TotalBalance.Amount.Should().Be(20m);
        }

        [Fact]
        public void ReleaseOrCancelPendingFunds_WhenExceedingPendingBalance_ShouldFailWithStatusConflict()
        {
            var wallet = Wallet.Create(Guid.NewGuid()).Value;
            wallet.AddPendingFunds(ValidMoney(10m));

            var releaseResult = wallet.ReleasePendingFunds(ValidMoney(15m));
            var cancelResult = wallet.CancelPendingFunds(ValidMoney(15m));

            releaseResult.IsFailure.Should().BeTrue();
            releaseResult.Error.Code.Should().Be("Wallet.ReleasePendingFunds");
            releaseResult.Error.Type.Should().Be(ErrorType.StatusConflict);

            cancelResult.IsFailure.Should().BeTrue();
            cancelResult.Error.Code.Should().Be("Wallet.CancelPendingFunds");
            cancelResult.Error.Type.Should().Be(ErrorType.StatusConflict);
        }
    }
}
