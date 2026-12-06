using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.SharedKernel;

namespace Ale_Codex.DidattikoGreen.Domain.ValueObjects
{
    public record Address
    {
        public string Street { get; init; }
        public string CivicNumber { get; init; }
        public string City { get; init; }
        public string CAP { get; init; }

        private Address() { }
        private Address(string street, string civicN, string city, string cap)
        {
            Street = street;
            CivicNumber = civicN;
            City = city;
            CAP = cap;
        }

        public static Result<Address> Create(string street, string civicN, string city, string cap)
        {
            if (string.IsNullOrWhiteSpace(street))
                return Result.Failure<Address>(new Error("Address street", "Street cannot be null or empty", ErrorType.Validation));

            if (string.IsNullOrWhiteSpace(civicN))
                return Result.Failure<Address>(new Error("Address civic number", "Civic number cannot be null or empty", ErrorType.Validation));

            if (string.IsNullOrWhiteSpace(city))
                return Result.Failure<Address>(new Error("Address city", "City cannot be null or empty", ErrorType.Validation));

            if (string.IsNullOrWhiteSpace(cap))
                return Result.Failure<Address>(new Error("Address CAP", "CAP must be exactly 5 numeric digits", ErrorType.Validation));

            var trimmedStreet = street.Trim();
            var trimmedCivic = civicN.Trim();
            var trimmedCity = city.Trim();
            var trimmedCap = cap.Trim();

            if (trimmedCap.Length != 5 || !trimmedCap.All(char.IsDigit))
                return Result.Failure<Address>(new Error("Address CAP", "CAP must be exactly 5 numeric digits", ErrorType.Validation));

            return Result.Success(new Address(trimmedStreet, trimmedCivic, trimmedCity, trimmedCap));
        }

        public override string ToString() => $"{Street} {CivicNumber}, {City} {CAP}";
    }
}
