using Ale_Codex.DidattikoGreen.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ale_Codex.DidattikoGreen.Domain.Books
{
    public interface IBookRepository : IRepository<Book>
    {
        Task<Book?> GetByISBNAsync(string isbn, CancellationToken cancellationToken = default);
        Task<IEnumerable<Book>> GetAllBySellerIdAsync(Guid sellerId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Book>> GetByBooksDetailsAsync(
            string? title = null,
            int? schoolYear = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            BookStatus? status = null,
            string? subject = null,
            CancellationToken cancellationToken = default
        );
        Task<Dictionary<string, int>> GetAvailableSellersCountByIsbnsAsync(
            List<string> isbns,
            CancellationToken cancellationToken = default
        );
    }
}
