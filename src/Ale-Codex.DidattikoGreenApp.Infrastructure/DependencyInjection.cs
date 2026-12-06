using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Books;
using Ale_Codex.DidattikoGreen.Domain.Carts;
using Ale_Codex.DidattikoGreen.Domain.Orders;
using Ale_Codex.DidattikoGreen.Domain.Users;
using Ale_Codex.DidattikoGreen.Domain.Wallets;
using Ale_Codex.DidattikoGreen.SharedKernel;
using Ale_Codex.DidattikoGreenApp.Infrastructure.Persistance;
using Ale_Codex.DidattikoGreenApp.Infrastructure.Persistance.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ale_Codex.DidattikoGreenApp.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? "Data Source=didattikogreen.db";

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite(connectionString));

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<IBookRepository, SqliteBookRepository>();
            services.AddScoped<ICartRepository, SqliteCartRepository>();
            services.AddScoped<IOrderRepository, SqliteOrderRepository>();
            services.AddScoped<IUserRepository, SqliteUserRepository>();
            services.AddScoped<IWalletRepository, SqliteWalletRepository>();

            return services;
        }
    }
}
