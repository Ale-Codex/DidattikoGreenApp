using System;
using System.Collections.Generic;
using System.Text;

namespace Ale_Codex.DidattikoGreen.SharedKernel
{
    public abstract class AggregateRoot : Entity
    {
        public readonly List<IDomainEvent> _domainEvents;

        public AggregateRoot() : base()
        {
            _domainEvents = new List<IDomainEvent>();
        }

        public AggregateRoot(Guid id) : base(id)
        {
            _domainEvents = new List<IDomainEvent>();
        }

        protected void Raise(IDomainEvent domainEvent)
        {
            _domainEvents.Add(domainEvent);
        }

        public void ClearEvents() => _domainEvents.Clear();
    }
}
