using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;

namespace Ale_Codex.DidattikoGreenApp.Application.Users.Queries.GetUserById
{
    public sealed class GetUserByIdQueryValidator : AbstractValidator<GetUserByIdQuery>
    {
        public GetUserByIdQueryValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId is required.");
        }
    }
}
