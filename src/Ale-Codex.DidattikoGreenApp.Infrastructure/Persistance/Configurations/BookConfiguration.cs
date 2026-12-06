using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Books;
using Ale_Codex.DidattikoGreen.Domain.Books.Value_Objects;
using Ale_Codex.DidattikoGreen.Domain.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ale_Codex.DidattikoGreenApp.Infrastructure.Persistance.Configurations
{
    public sealed class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.ToTable("Books");

            builder.HasKey(b => b.Id);

            builder.Property(b => b.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(b => b.SellerId)
                .IsRequired();

            // Value Object a singolo valore -> HasConversion
            builder.Property(b => b.ISBNCode)
                .HasConversion(
                    isbn => isbn.Value,
                    value => ISBN.Create(value).Value)
                .HasColumnName("ISBN")
                .IsRequired()
                .HasMaxLength(13);

            builder.Property(b => b.Subject)
                .HasConversion(
                    subject => subject.Value,
                    value => Subject.Create(value).Value)
                .HasColumnName("Subject")
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(b => b.SchoolYear)
                .IsRequired();

            builder.Property(b => b.PublicationYear)
                .IsRequired();

            builder.Property(b => b.Price)
                .HasConversion(
                    money => money.Amount,
                    amount => Money.Create(amount).Value)
                .HasColumnName("Price")
                .IsRequired();

            builder.Property(b => b.Status)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(b => b.MainPhoto)
                .HasConversion(
                    photo => photo.Value,
                    value => ImageUrl.Create(value).Value)
                .HasColumnName("MainPhotoUrl")
                .IsRequired()
                .HasMaxLength(500);

            // Value Object multi-proprietà -> OwnsOne
            builder.OwnsOne(b => b.Impact, impact =>
            {
                impact.Property(i => i.Co2SavedKg)
                    .HasColumnName("Co2SavedKg")
                    .IsRequired();

                impact.Property(i => i.WaterSavedLiters)
                    .HasColumnName("WaterSavedLiters")
                    .IsRequired();

                impact.Ignore(i => i.TreesSaved);
            });

            builder.Property(b => b.IsAvailable)
                .IsRequired();

            builder.Property(b => b.IsSold)
                .IsRequired();

            // Proprietà calcolate -> Ignorate sul DB
            builder.Ignore(b => b.RatingsNumber);
            builder.Ignore(b => b.AverageRating);

            // Collezione incapsulata di Value Object -> OwnsMany + Backing Field
            builder.OwnsMany(b => b.Reviews, review =>
            {
                review.ToTable("BookReviews");

                review.WithOwner().HasForeignKey("BookId");

                review.Property<Guid>("Id");
                review.HasKey("Id");

                review.Property(r => r.CustomerId)
                    .IsRequired();

                review.OwnsOne(r => r.CustomerName, name =>
                {
                    name.Property(n => n.FirstName)
                        .HasColumnName("CustomerFirstName")
                        .IsRequired()
                        .HasMaxLength(100);

                    name.Property(n => n.LastName)
                        .HasColumnName("CustomerLastName")
                        .IsRequired()
                        .HasMaxLength(100);

                    name.Ignore(n => n.Value);
                });

                review.Property(r => r.Rating)
                    .IsRequired();

                review.Property(r => r.CreatedAt)
                    .IsRequired();
            });

            builder.Navigation(b => b.Reviews)
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            // Indici per le query di ricerca catalogo
            builder.HasIndex(b => b.SellerId);
            builder.HasIndex(b => b.ISBNCode);
            builder.HasIndex(b => b.IsAvailable);
        }
    }
}
