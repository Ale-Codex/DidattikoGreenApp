using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.SharedKernel;

namespace Ale_Codex.DidattikoGreen.Domain.Carts.Events
{
    public record BookRemovedFromCartEvent(Guid UserId, Guid CartId, Guid BookId) : DomainEvent { }
}
