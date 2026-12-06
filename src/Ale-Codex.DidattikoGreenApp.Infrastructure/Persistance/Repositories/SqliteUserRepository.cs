using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Users;
using Ale_Codex.DidattikoGreen.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Ale_Codex.DidattikoGreenApp.Infrastructure.Persistance.Repositories
{
    public sealed class SqliteUserRepository : SqliteRepository<User>, IUserRepository
    {
        public SqliteUserRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<User?> GetByPhoneNumberAsync(
            string phoneNumber,
            CancellationToken cancellationToken = default)
        {
            var phoneResult = PhoneNumber.Create(phoneNumber);
            if (phoneResult.IsFailure)
                return null;

            return await DbSet
                .FirstOrDefaultAsync(u => u.Number == phoneResult.Value, cancellationToken);
        }

        public async Task<User?> GetByEmailAsync(
            string email,
            CancellationToken cancellationToken = default)
        {
            var emailResult = Email.Create(email);
            if (emailResult.IsFailure)
                return null;

            return await DbSet
                .FirstOrDefaultAsync(u => u.Email == emailResult.Value, cancellationToken);
        }
    }
}
