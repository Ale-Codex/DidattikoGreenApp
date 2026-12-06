using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace Ale_Codex.DidattikoGreenApp.Infrastructure.Persistance.Repositories
{
    public sealed class SqliteOrderRepository : SqliteRepository<Order>, IOrderRepository
    {
        public SqliteOrderRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IReadOnlyCollection<Order>> GetAllByCustomerIdAsync(
            Guid customerId,
            CancellationToken token = default)
        {
            return await DbSet
                .AsNoTracking()
                .Where(o => o.CustomerId == customerId)
                .OrderByDescending(o => o.Date)
                .ToListAsync(token);
        }

        public async Task<IReadOnlyCollection<Order>> GetAllBySellerIdAsync(
            Guid sellerId,
            CancellationToken token = default)
        {
            return await DbSet
                .AsNoTracking()
                .Where(o => o.Items.Any(i => i.SellerId == sellerId))
                .OrderByDescending(o => o.Date)
                .ToListAsync(token);
        }

        public async Task<Order?> GetByBookIdAsync(
            Guid bookId,
            CancellationToken token = default)
        {
            return await DbSet
                .FirstOrDefaultAsync(o => o.Items.Any(i => i.BookId == bookId), token);
        }
    }
}
