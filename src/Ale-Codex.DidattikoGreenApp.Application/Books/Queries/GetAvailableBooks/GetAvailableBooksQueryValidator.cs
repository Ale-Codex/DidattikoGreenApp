using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;

namespace Ale_Codex.DidattikoGreenApp.Application.Books.Queries.GetAvailableBooks
{
    public sealed class GetAvailableBooksQueryValidator : AbstractValidator<GetAvailableBooksQuery>
    {
        public GetAvailableBooksQueryValidator()
        {
            RuleFor(x => x.Title)
                .MaximumLength(150).WithMessage("Title cannot exceed 150 characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.Title));

            RuleFor(x => x.SchoolYear)
                .InclusiveBetween(1, 5).WithMessage("SchoolYear must be between 1 and 5.")
                .When(x => x.SchoolYear.HasValue);

            RuleFor(x => x.MinPrice)
                .GreaterThanOrEqualTo(0).WithMessage("MinPrice cannot be negative.")
                .When(x => x.MinPrice.HasValue);

            RuleFor(x => x.MaxPrice)
                .GreaterThan(0).WithMessage("MaxPrice must be greater than zero.")
                .When(x => x.MaxPrice.HasValue);

            RuleFor(x => x.MaxPrice)
                .GreaterThanOrEqualTo(x => x.MinPrice!.Value)
                .WithMessage("MaxPrice must be greater than or equal to MinPrice.")
                .When(x => x.MinPrice.HasValue && x.MaxPrice.HasValue);

            RuleFor(x => x.Subject)
                .MaximumLength(60).WithMessage("Subject cannot exceed 60 characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.Subject));

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Invalid book status.")
                .When(x => x.Status.HasValue);
        }
    }
}
