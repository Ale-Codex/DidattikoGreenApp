using Ale_Codex.DidattikoGreen.Domain.ValueObjects;
using Ale_Codex.DidattikoGreen.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ale_Codex.DidattikoGreen.Domain.Books.Value_Objects
{
    public record BookReview
    {
        public Guid CustomerId { get; init; }
        public FullName CustomerName { get; init; }
        public int Rating { get; init; }
        public DateTime CreatedAt { get; init; }

        private BookReview() { }

        private BookReview(Guid custId, FullName custName, int rating)
        {
            CustomerId = custId;
            CustomerName = custName;
            Rating = rating;
            CreatedAt = DateTime.UtcNow;
        }

        public static Result<BookReview> Create(Guid custId, FullName custName, int rating)
        {
            if (custId == Guid.Empty)
                return Result.Failure<BookReview>(new Error("Review.CustomerId", "Customer id cannot be empty.", ErrorType.Validation));

            if (custName is null)
                return Result.Failure<BookReview>(new Error("Review.CustomerName", "Customer name cannot be null.", ErrorType.Validation));

            if (rating < 1 || rating > 5)
                return Result.Failure<BookReview>(new Error("Review.InvalidRating", "The rating must be between 1 and 5 stars.", ErrorType.Validation));

            return Result.Success(new BookReview(custId, custName, rating));
        }

        public override string ToString() => $"{CustomerName} ({Rating}/5) - {CreatedAt:yyyy-MM-dd}";
    }
}
