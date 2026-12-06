using System;
using System.Collections.Generic;
using System.Text;

namespace Ale_Codex.DidattikoGreen.SharedKernel
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken token = default);
    }
}
