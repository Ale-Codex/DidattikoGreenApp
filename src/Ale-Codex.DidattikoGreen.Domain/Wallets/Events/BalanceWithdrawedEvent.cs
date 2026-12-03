using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Shared;
using Ale_Codex.DidattikoGreen.SharedKernel;

namespace Ale_Codex.DidattikoGreen.Domain.Wallets.Events
{
    public record BalanceWithdrawedEvent(Guid UserId, Money Money) : DomainEvent;
}
