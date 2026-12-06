using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.SharedKernel;

namespace Ale_Codex.DidattikoGreen.Domain.Orders
{
    public interface IOrderRepository : IRepository<Order>
    {
        Task<IReadOnlyCollection<Order>> GetAllByCustomerIdAsync(Guid customerId, CancellationToken token = default);
        Task<IReadOnlyCollection<Order>> GetAllBySellerIdAsync(Guid sellerId, CancellationToken token = default);
        Task<Order?> GetByBookIdAsync(Guid bookId, CancellationToken token = default);
    }
}
