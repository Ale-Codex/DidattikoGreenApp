using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreenApp.Application.Shared.Dto;

namespace Ale_Codex.DidattikoGreenApp.Application.Books.Dto
{
    public record BookDto(
    Guid Id,
    string Title,
    Guid SellerId,
    string IsbnCode,
    string Subject,
    int SchoolYear,
    int PublicationYear,
    decimal Price,
    string Status,
    string MainPhotoUrl,
    EnvironmentalImpactDto Impact,
    bool IsAvailable,
    bool IsSold,
    int RatingsNumber,
    double AverageRating,
    IReadOnlyCollection<BookReviewDto> Reviews);
}
