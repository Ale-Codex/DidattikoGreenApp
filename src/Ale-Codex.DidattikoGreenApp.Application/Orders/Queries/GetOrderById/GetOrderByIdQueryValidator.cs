using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;

namespace Ale_Codex.DidattikoGreenApp.Application.Orders.Queries.GetOrderById
{
    public sealed class GetOrderByIdQueryValidator : AbstractValidator<GetOrderByIdQuery>
    {
        public GetOrderByIdQueryValidator()
        {
            RuleFor(x => x.OrderId)
                .NotEmpty().WithMessage("OrderId is required.");
        }
    }
}
