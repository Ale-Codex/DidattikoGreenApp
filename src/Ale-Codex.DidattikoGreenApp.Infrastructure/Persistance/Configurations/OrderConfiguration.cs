using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Orders;
using Ale_Codex.DidattikoGreen.Domain.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ale_Codex.DidattikoGreenApp.Infrastructure.Persistance.Configurations
{
    public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders");

            builder.HasKey(o => o.Id);

            builder.Property(o => o.CustomerId)
                .IsRequired();

            builder.Property(o => o.Date)
                .IsRequired();

            // Value Object multi-proprietà -> OwnsOne
            builder.OwnsOne(o => o.PaymentDetails, payment =>
            {
                payment.Property(p => p.PaymentMethod)
                    .HasConversion<string>()
                    .HasColumnName("PaymentMethod")
                    .IsRequired()
                    .HasMaxLength(50);

                payment.Property(p => p.Description)
                    .HasColumnName("PaymentDescription")
                    .IsRequired()
                    .HasMaxLength(300);

                payment.Property(p => p.GreenTokensUsed)
                    .HasColumnName("GreenTokensUsed")
                    .IsRequired();
            });

            builder.Property(o => o.TotalPrice)
                .HasConversion(
                    money => money.Amount,
                    amount => Money.Create(amount).Value)
                .HasColumnName("TotalPrice")
                .IsRequired();

            builder.Property(o => o.Status)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(50);

            // Collezione incapsulata di Entity figlia -> OwnsMany + Backing Field
            builder.OwnsMany(o => o.Items, item =>
            {
                item.ToTable("OrderItems");

                item.WithOwner().HasForeignKey("OrderId");

                item.HasKey(i => i.Id);
                item.Property(i => i.Id).ValueGeneratedNever();

                item.Property(i => i.BookId)
                    .IsRequired();

                item.Property(i => i.SellerId)
                    .IsRequired();

                item.Property(i => i.BookTitle)
                    .IsRequired()
                    .HasMaxLength(200);

                item.Property(i => i.Price)
                    .HasConversion(
                        money => money.Amount,
                        amount => Money.Create(amount).Value)
                    .HasColumnName("Price")
                    .IsRequired();

                item.Property(i => i.MainPhoto)
                    .HasConversion(
                        photo => photo.Value,
                        value => ImageUrl.Create(value).Value)
                    .HasColumnName("MainPhotoUrl")
                    .IsRequired()
                    .HasMaxLength(500);

                // Indici sulle righe d'ordine per le query GetOrdersBySeller e GetOrderByBookId
                item.HasIndex(i => i.SellerId);
                item.HasIndex(i => i.BookId);
            });

            builder.Navigation(o => o.Items)
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            // Indice per la query GetOrdersByCustomer
            builder.HasIndex(o => o.CustomerId);
        }
    }
}
