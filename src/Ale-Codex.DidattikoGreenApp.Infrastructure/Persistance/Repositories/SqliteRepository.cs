using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Ale_Codex.DidattikoGreenApp.Infrastructure.Persistance.Repositories
{
    public abstract class SqliteRepository<T> : IRepository<T> where T : AggregateRoot
    {
        protected readonly AppDbContext Context;
        protected readonly DbSet<T> DbSet;

        protected SqliteRepository(AppDbContext context)
        {
            Context = context;
            DbSet = context.Set<T>();
        }

        public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken token = default)
            => await DbSet.FirstOrDefaultAsync(e => e.Id == id, token);

        public virtual async Task<List<T>> GetAllAsync(CancellationToken token = default)
            => await DbSet.AsNoTracking().ToListAsync(token);

        public virtual async Task<List<T>> GetByIdsAsync(List<Guid> ids, CancellationToken token = default)
        {
            if (ids is null || ids.Count == 0)
                return [];

            return await DbSet
                .Where(e => ids.Contains(e.Id))
                .ToListAsync(token);
        }

        public virtual void Add(T entity)
            => DbSet.Add(entity);

        public virtual void Remove(T entity)
            => DbSet.Remove(entity);
    }
}
