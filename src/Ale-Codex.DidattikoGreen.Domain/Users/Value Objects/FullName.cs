using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Ale_Codex.DidattikoGreen.SharedKernel;

namespace Ale_Codex.DidattikoGreen.Domain.ValueObjects
{
    public sealed partial record FullName
    {
        private static readonly Regex OnlyLettersRegex = new(@"^\p{L}+(?: \p{L}+)*$");

        public string FirstName { get; }
        public string LastName { get; }
        public string Value => $"{FirstName} {LastName}";

        private FullName(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }

        public static Result<FullName> Create(string firstName, string lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                return Result.Failure<FullName>(Error.Validation("Name", "Name cannot be null or white spaces"));

            if (string.IsNullOrWhiteSpace(lastName))
                return Result.Failure<FullName>(Error.Validation("Surname", "Surname cannot be null or white spaces"));

            var trimmedFirstName = firstName.Trim();
            var trimmedLastName = lastName.Trim();

            if (!OnlyLettersRegex.IsMatch(trimmedFirstName))
                return Result.Failure<FullName>(Error.Validation("Name", "Name can only contain letters"));

            if (!OnlyLettersRegex.IsMatch(trimmedLastName))
                return Result.Failure<FullName>(Error.Validation("Surname", "Surname can only contain letters"));

            return Result.Success(new FullName(trimmedFirstName, trimmedLastName));
        }

        public override string ToString() => Value;
    }
}
