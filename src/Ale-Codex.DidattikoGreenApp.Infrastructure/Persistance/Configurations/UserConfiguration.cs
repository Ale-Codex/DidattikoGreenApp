using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Users;
using Ale_Codex.DidattikoGreen.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ale_Codex.DidattikoGreenApp.Infrastructure.Persistance.Configurations
{
    public sealed class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.Id);

            builder.OwnsOne(u => u.FullName, name =>
            {
                name.Property(n => n.FirstName)
                    .HasColumnName("FirstName")
                    .IsRequired()
                    .HasMaxLength(100);

                name.Property(n => n.LastName)
                    .HasColumnName("LastName")
                    .IsRequired()
                    .HasMaxLength(100);

                name.Ignore(n => n.Value);
            });

            builder.Property(u => u.Email)
                .HasConversion(
                    email => email.Value,
                    value => Email.Create(value).Value)
                .HasColumnName("Email")
                .IsRequired()
                .HasMaxLength(255);

            builder.OwnsOne(u => u.Address, address =>
            {
                address.Property(a => a.Street)
                    .HasColumnName("Street")
                    .IsRequired()
                    .HasMaxLength(200);

                address.Property(a => a.CivicNumber)
                    .HasColumnName("CivicNumber")
                    .IsRequired()
                    .HasMaxLength(20);

                address.Property(a => a.City)
                    .HasColumnName("City")
                    .IsRequired()
                    .HasMaxLength(100);

                address.Property(a => a.CAP)
                    .HasColumnName("CAP")
                    .IsRequired()
                    .HasMaxLength(5);
            });

            builder.Property(u => u.Number)
                .HasConversion(
                    phone => phone.Value,
                    value => PhoneNumber.Create(value).Value)
                .HasColumnName("PhoneNumber")
                .IsRequired()
                .HasMaxLength(15);

            builder.Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(500);

            // Indice univoco sull'email per login e ricerca
            builder.HasIndex(u => u.Email)
                .IsUnique();
        }
    }
}
