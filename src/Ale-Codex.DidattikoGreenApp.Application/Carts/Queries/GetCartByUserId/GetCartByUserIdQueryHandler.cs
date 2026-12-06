using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Carts;
using Ale_Codex.DidattikoGreen.SharedKernel;
using Ale_Codex.DidattikoGreenApp.Application.Carts.Dto;
using Ale_Codex.DidattikoGreenApp.Application.Carts.Mapper;
using MediatR;

namespace Ale_Codex.DidattikoGreenApp.Application.Carts.Queries.GetCartByUserId
{
    public sealed class GetCartByUserIdQueryHandler(ICartRepository cartRepository): IRequestHandler<GetCartByUserIdQuery, Result<CartDto>>
    {
        public async Task<Result<CartDto>> Handle(GetCartByUserIdQuery request, CancellationToken cancellationToken)
        {
            var cart = await cartRepository.GetByUserIdAsync(request.UserId, cancellationToken);
            if (cart is null)
                return Result.Failure<CartDto>(Error.NotFound("Cart.NotFound", "Cart not found for the specified user."));

            return Result.Success(cart.ToDto());
        }
    }
}
