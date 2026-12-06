using Ale_Codex.DidattikoGreen.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Ale_Codex.DidattikoGreen.Domain.Books.Value_Objects
{
    public record Subject
    {
        public string Value { get; init; }

        private Subject() { }

        private Subject(string val) => Value = val;

        public static Result<Subject> Create(string val)
        {
            if (string.IsNullOrWhiteSpace(val))
                return Result.Failure<Subject>(new Error("Subject.Empty", "Subject cannot be null or empty.", ErrorType.Validation));

            var trimmedVal = val.Trim();

            if (!Regex.IsMatch(trimmedVal, @"^[\p{L}\p{N}\s\-\'\.&]+$"))
                return Result.Failure<Subject>(new Error("Subject.InvalidFormat", "Subject contains invalid characters.", ErrorType.Validation));

            return Result.Success(new Subject(trimmedVal));
        }

        public override string ToString() => Value;
    }
}
