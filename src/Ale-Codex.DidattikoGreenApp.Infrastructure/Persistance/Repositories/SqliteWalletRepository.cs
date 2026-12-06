using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Wallets;
using Microsoft.EntityFrameworkCore;

namespace Ale_Codex.DidattikoGreenApp.Infrastructure.Persistance.Repositories
{
    public sealed class SqliteWalletRepository : SqliteRepository<Wallet>, IWalletRepository
    {
        public SqliteWalletRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Wallet?> GetByUserIdAsync(
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            return await DbSet
                .FirstOrDefaultAsync(w => w.UserId == userId, cancellationToken);
        }
    }
}
