using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.SharedKernel;

namespace Ale_Codex.DidattikoGreen.Domain.Books.Events
{
    public record BookSoldEvent(Guid Id) : DomainEvent;
}
