using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;

namespace Ale_Codex.DidattikoGreenApp.Application.Carts.Commands.AddCart
{
    public sealed class AddCartCommandValidator : AbstractValidator<AddCartCommand>
    {
        public AddCartCommandValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty()
                .WithMessage("User id cannot be empty.");
        }
    }
}
