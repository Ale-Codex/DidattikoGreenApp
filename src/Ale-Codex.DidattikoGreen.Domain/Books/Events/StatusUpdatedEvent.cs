using Ale_Codex.DidattikoGreen.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ale_Codex.DidattikoGreen.Domain.Books.Events
{
    public record StatusUpdatedEvent(Guid BookId, BookStatus OldStatus, BookStatus NewStatus) : DomainEvent { }
}
