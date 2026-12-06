using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.SharedKernel;

namespace Ale_Codex.DidattikoGreen.Domain.Wallets.Events
{
    public record GreenTokensAddedEvent(Guid Id, int Amount) : DomainEvent;
}
