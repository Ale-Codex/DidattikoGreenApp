using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.SharedKernel;

namespace Ale_Codex.DidattikoGreen.Domain.Carts
{
    public interface ICartRepository : IRepository<Cart>
    {
        Task<Cart?> GetByUserIdAsync(Guid userId, CancellationToken token = default);
    }
}
