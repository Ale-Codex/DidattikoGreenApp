using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;

namespace Ale_Codex.DidattikoGreenApp.Application.Carts.Queries.GetCartByUserId
{
    public sealed class GetCartByUserIdQueryValidator : AbstractValidator<GetCartByUserIdQuery>
    {
        public GetCartByUserIdQueryValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId is required.");
        }
    }
}
