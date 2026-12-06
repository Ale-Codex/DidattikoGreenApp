using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Wallets;
using Ale_Codex.DidattikoGreenApp.Application.Wallets.Dto;

namespace Ale_Codex.DidattikoGreenApp.Application.Wallets.Mapper
{
    public static class WalletMapper
    {
        public static WalletDto ToDto(this Wallet wallet) =>
            new(
                wallet.Id,
                wallet.UserId,
                wallet.AvailableBalance.Amount,
                wallet.PendingBalance.Amount,
                wallet.TotalBalance.Amount,
                wallet.GreenTokenAmount,
                wallet.GreenTokenAmount * Wallet.GreenTokenEuroValue);
    }
}
