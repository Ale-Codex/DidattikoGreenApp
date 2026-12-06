using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Shared;
using Ale_Codex.DidattikoGreen.Domain.Wallets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ale_Codex.DidattikoGreenApp.Infrastructure.Persistance.Configurations
{
    public sealed class WalletConfiguration : IEntityTypeConfiguration<Wallet>
    {
        public void Configure(EntityTypeBuilder<Wallet> builder)
        {
            builder.ToTable("Wallets");

            builder.HasKey(w => w.Id);

            builder.Property(w => w.UserId)
                .IsRequired();

            // Un utente ha un solo wallet
            builder.HasIndex(w => w.UserId)
                .IsUnique();

            builder.Property(w => w.AvailableBalance)
                .HasConversion(
                    money => money.Amount,
                    amount => Money.Create(amount).Value)
                .HasColumnName("AvailableBalance")
                .IsRequired();

            builder.Property(w => w.PendingBalance)
                .HasConversion(
                    money => money.Amount,
                    amount => Money.Create(amount).Value)
                .HasColumnName("PendingBalance")
                .IsRequired();

            builder.Property(w => w.GreenTokenAmount)
                .IsRequired();

            // Proprietà calcolata -> Ignorata sul DB
            builder.Ignore(w => w.TotalBalance);
        }
    }
}
