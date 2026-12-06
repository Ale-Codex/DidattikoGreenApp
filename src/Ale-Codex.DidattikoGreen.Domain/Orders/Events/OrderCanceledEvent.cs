using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.SharedKernel;

namespace Ale_Codex.DidattikoGreen.Domain.Orders.Events
{
    public record OrderCanceledEvent(Guid OrderId) : DomainEvent { }
}
