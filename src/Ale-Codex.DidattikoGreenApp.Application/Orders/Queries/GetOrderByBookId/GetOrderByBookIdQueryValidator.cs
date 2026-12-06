using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;

namespace Ale_Codex.DidattikoGreenApp.Application.Orders.Queries.GetOrderByBookId
{
    public sealed class GetOrderByBookIdQueryValidator : AbstractValidator<GetOrderByBookIdQuery>
    {
        public GetOrderByBookIdQueryValidator()
        {
            RuleFor(x => x.BookId)
                .NotEmpty().WithMessage("BookId is required.");
        }
    }
}
