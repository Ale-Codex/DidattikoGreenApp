using Ale_Codex.DidattikoGreen.Domain.Books.Value_Objects;
using Ale_Codex.DidattikoGreen.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ale_Codex.DidattikoGreen.Domain.Books.Events
{
    public record ReviewRemovedEvent(Guid BookId, BookReview Review) : DomainEvent { }
}
