using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;

namespace Ale_Codex.DidattikoGreenApp.Application.Books.Queries.GetBookById
{
    public sealed class GetBookByIdQueryValidator : AbstractValidator<GetBookByIdQuery>
    {
        public GetBookByIdQueryValidator()
        {
            RuleFor(x => x.BookId)
                .NotEmpty().WithMessage("BookId is required.");
        }
    }
}
