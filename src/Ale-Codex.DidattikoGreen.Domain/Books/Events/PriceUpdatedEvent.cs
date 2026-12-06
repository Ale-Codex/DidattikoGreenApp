using Ale_Codex.DidattikoGreen.Domain.Shared;
using Ale_Codex.DidattikoGreen.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ale_Codex.DidattikoGreen.Domain.Books.Events
{
    public record PriceUpdatedEvent(Guid BookId, Money OldPrice, Money NewPrice) : DomainEvent { }
}
