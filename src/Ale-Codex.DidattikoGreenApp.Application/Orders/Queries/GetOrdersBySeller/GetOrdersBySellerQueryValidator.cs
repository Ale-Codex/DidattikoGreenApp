using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;

namespace Ale_Codex.DidattikoGreenApp.Application.Orders.Queries.GetOrdersBySeller
{
    public sealed class GetOrdersBySellerQueryValidator : AbstractValidator<GetOrdersBySellerQuery>
    {
        public GetOrdersBySellerQueryValidator()
        {
            RuleFor(x => x.SellerId)
                .NotEmpty().WithMessage("SellerId is required.");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Invalid order status.")
                .When(x => x.Status.HasValue);
        }
    }
}
