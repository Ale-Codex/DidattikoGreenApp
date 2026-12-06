using System;
using System.Collections.Generic;
using System.Text;

namespace Ale_Codex.DidattikoGreenApp.Application.Wallets.Dto
{
    public record WalletDto(
    Guid Id,
    Guid UserId,
    decimal AvailableBalance,
    decimal PendingBalance,
    decimal TotalBalance,
    int GreenTokenAmount,
    decimal GreenTokenEuroValue);
}
