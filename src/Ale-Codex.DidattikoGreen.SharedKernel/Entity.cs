using System;
using System.Collections.Generic;
using System.Text;

namespace Ale_Codex.DidattikoGreen.SharedKernel
{
    public abstract class Entity
    {
        public Guid Id { get; private set; }

        public Entity()
        {
            Id = Guid.NewGuid();
        }

        public Entity(Guid id)
        {
            Id = id;
        }
    }
}
