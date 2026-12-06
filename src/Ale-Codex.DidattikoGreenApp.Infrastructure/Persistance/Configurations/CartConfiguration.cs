using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Carts;
using Ale_Codex.DidattikoGreen.Domain.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ale_Codex.DidattikoGreenApp.Infrastructure.Persistance.Configurations
{
    public sealed class CartConfiguration : IEntityTypeConfiguration<Cart>
    {
        public void Configure(EntityTypeBuilder<Cart> builder)
        {
            builder.ToTable("Carts");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.UserId)
                .IsRequired();

            // Un utente ha un solo carrello
            builder.HasIndex(c => c.UserId)
                .IsUnique();

            // Proprietà calcolate -> Ignorate sul DB
            builder.Ignore(c => c.TotalPrice);
            builder.Ignore(c => c.TotalImpact);

            // Collezione incapsulata di Entity figlia -> OwnsMany + Backing Field
            builder.OwnsMany(c => c.Items, item =>
            {
                item.ToTable("CartItems");

                item.WithOwner().HasForeignKey("CartId");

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

                item.OwnsOne(i => i.Impact, impact =>
                {
                    impact.Property(im => im.Co2SavedKg)
                        .HasColumnName("Co2SavedKg")
                        .IsRequired();

                    impact.Property(im => im.WaterSavedLiters)
                        .HasColumnName("WaterSavedLiters")
                        .IsRequired();

                    impact.Ignore(im => im.TreesSaved);
                });

                item.HasIndex(i => i.BookId);
            });

            builder.Navigation(c => c.Items)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
