using System;
using System.Collections.Generic;
using System.Text;
using MediatR;

namespace Ale_Codex.DidattikoGreen.SharedKernel
{
    public interface IDomainEvent : INotification
    {
        DateTime OccurredOnUtc { get; }
    }

    public abstract record DomainEvent : IDomainEvent
    {
        public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
    }
}
