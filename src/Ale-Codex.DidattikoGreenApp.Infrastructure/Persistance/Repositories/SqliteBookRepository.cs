using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Books;
using Ale_Codex.DidattikoGreen.Domain.Books.Value_Objects;
using Ale_Codex.DidattikoGreen.Domain.Shared;
using Microsoft.EntityFrameworkCore;

namespace Ale_Codex.DidattikoGreenApp.Infrastructure.Persistance.Repositories
{
    public sealed class SqliteBookRepository : SqliteRepository<Book>, IBookRepository
    {
        public SqliteBookRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Book?> GetByISBNAsync(string isbn, CancellationToken cancellationToken = default)
        {
            var isbnResult = ISBN.Create(isbn);
            if (isbnResult.IsFailure)
                return null;

            return await DbSet
                .FirstOrDefaultAsync(b => b.ISBNCode == isbnResult.Value, cancellationToken);
        }

        public async Task<IEnumerable<Book>> GetAllBySellerIdAsync(
            Guid sellerId,
            CancellationToken cancellationToken = default)
        {
            return await DbSet
                .AsNoTracking()
                .Where(b => b.SellerId == sellerId)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Book>> GetByBooksDetailsAsync(
            string? title = null,
            int? schoolYear = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            BookStatus? status = null,
            string? subject = null,
            CancellationToken cancellationToken = default)
        {
            var query = DbSet
                .AsNoTracking()
                .Where(b => b.IsAvailable && !b.IsSold);

            if (!string.IsNullOrWhiteSpace(title))
            {
                var pattern = $"%{title.Trim()}%";
                query = query.Where(b => EF.Functions.Like(b.Title, pattern));
            }

            if (schoolYear.HasValue)
            {
                query = query.Where(b => b.SchoolYear == schoolYear.Value);
            }

            if (minPrice.HasValue)
            {
                query = query.Where(b => EF.Property<decimal>(b, nameof(Book.Price)) >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(b => EF.Property<decimal>(b, nameof(Book.Price)) <= maxPrice.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(b => b.Status == status.Value);
            }

            if (!string.IsNullOrWhiteSpace(subject))
            {
                var subjectResult = Subject.Create(subject);
                if (subjectResult.IsSuccess)
                    query = query.Where(b => b.Subject == subjectResult.Value);
            }

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<Dictionary<string, int>> GetAvailableSellersCountByIsbnsAsync(
            List<string> isbns,
            CancellationToken cancellationToken = default)
        {
            if (isbns is null || isbns.Count == 0)
                return new Dictionary<string, int>();

            var validIsbns = isbns
                .Select(i => ISBN.Create(i))
                .Where(r => r.IsSuccess)
                .Select(r => r.Value)
                .Distinct()
                .ToList();

            if (validIsbns.Count == 0)
                return new Dictionary<string, int>();

            var matches = await DbSet
                .AsNoTracking()
                .Where(b => b.IsAvailable && !b.IsSold && validIsbns.Contains(b.ISBNCode))
                .Select(b => new { Isbn = b.ISBNCode, b.SellerId })
                .ToListAsync(cancellationToken);

            return matches
                .GroupBy(x => x.Isbn.Value)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.SellerId).Distinct().Count());
        }
    }
}
