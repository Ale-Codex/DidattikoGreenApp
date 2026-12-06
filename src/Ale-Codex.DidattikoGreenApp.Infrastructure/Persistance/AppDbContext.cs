using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Books;
using Ale_Codex.DidattikoGreen.Domain.Carts;
using Ale_Codex.DidattikoGreen.Domain.Orders;
using Ale_Codex.DidattikoGreen.Domain.Users;
using Ale_Codex.DidattikoGreen.Domain.Wallets;
using Microsoft.EntityFrameworkCore;

namespace Ale_Codex.DidattikoGreenApp.Infrastructure.Persistance
{
    public sealed class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Book> Books => Set<Book>();
        public DbSet<Cart> Carts => Set<Cart>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Wallet> Wallets => Set<Wallet>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Applica automaticamente tutte le IEntityTypeConfiguration<T> presenti nell'assembly
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            base.OnModelCreating(modelBuilder);
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            // SQLite non supporta filtri/ordinamenti nativi su decimal: conversione globale a double
            configurationBuilder.Properties<decimal>()
                .HaveConversion<double>();

            base.ConfigureConventions(configurationBuilder);
        }
    }
}
