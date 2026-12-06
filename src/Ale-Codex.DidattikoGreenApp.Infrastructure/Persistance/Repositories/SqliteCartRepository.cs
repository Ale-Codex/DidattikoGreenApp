using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Carts;
using Microsoft.EntityFrameworkCore;

namespace Ale_Codex.DidattikoGreenApp.Infrastructure.Persistance.Repositories
{
    public sealed class SqliteCartRepository : SqliteRepository<Cart>, ICartRepository
    {
        public SqliteCartRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Cart?> GetByUserIdAsync(Guid userId, CancellationToken token = default)
        {
            return await DbSet
                .FirstOrDefaultAsync(c => c.UserId == userId, token);
        }
    }
}
