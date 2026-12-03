using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.SharedKernel;

namespace Ale_Codex.DidattikoGreen.Domain.ValueObjects
{
    public record Email
    {
        public string Value { get; init; }

        private Email() { }
        private Email(string mail) => Value = mail;

        public static Result<Email> Create(string fullEmail)
        {
            if (string.IsNullOrWhiteSpace(fullEmail))
                return Result.Failure<Email>(new Error("Email creation", "Email cannot be null or white spaces", ErrorType.Validation));

            var trimmedEmail = fullEmail.Trim();

            if (!System.Net.Mail.MailAddress.TryCreate(trimmedEmail, out _))
                return Result.Failure<Email>(new Error("Email", "Email incorrect format", ErrorType.Validation));

            return Result.Success(new Email(trimmedEmail));
        }
    }
}
