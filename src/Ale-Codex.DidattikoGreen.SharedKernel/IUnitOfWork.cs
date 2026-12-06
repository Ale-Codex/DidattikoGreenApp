using System;
using System.Collections.Generic;
using System.Text;

namespace Ale_Codex.DidattikoGreen.SharedKernel
{
    git pull origin mainpublic interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken token = default);
    }
}
