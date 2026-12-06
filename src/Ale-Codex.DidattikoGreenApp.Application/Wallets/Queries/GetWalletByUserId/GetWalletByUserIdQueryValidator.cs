using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;

namespace Ale_Codex.DidattikoGreenApp.Application.Wallets.Queries.GetWalletByUserId
{
    public sealed class GetWalletByUserIdQueryValidator : AbstractValidator<GetWalletByUserIdQuery>
    {
        public GetWalletByUserIdQueryValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId is required.");
        }
    }
}
