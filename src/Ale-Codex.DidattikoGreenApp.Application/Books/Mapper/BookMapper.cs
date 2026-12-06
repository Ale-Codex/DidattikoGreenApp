using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Books;
using Ale_Codex.DidattikoGreen.Domain.Books.Value_Objects;
using Ale_Codex.DidattikoGreenApp.Application.Books.Dto;
using Ale_Codex.DidattikoGreenApp.Application.Shared.Mapper;

namespace Ale_Codex.DidattikoGreenApp.Application.Books.Mapper
{
    public static class BookMapper
    {
        public static BookReviewDto ToDto(this BookReview review) =>
            new(
                review.CustomerId,
                review.CustomerName.Value,
                review.Rating,
                review.CreatedAt);

        public static BookDto ToDto(this Book book) =>
            new(
                book.Id,
                book.Title,
                book.SellerId,
                book.ISBNCode.Value,
                book.Subject.Value,
                book.SchoolYear,
                book.PublicationYear,
                book.Price.Amount,
                book.Status.ToString(),
                book.MainPhoto.Value,
                book.Impact.ToDto(),
                book.IsAvailable,
                book.IsSold,
                book.RatingsNumber,
                book.AverageRating,
                book.Reviews.Select(r => r.ToDto()).ToList().AsReadOnly());
    }
}
