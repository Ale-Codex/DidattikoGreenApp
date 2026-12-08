using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Carts;
using Ale_Codex.DidattikoGreen.SharedKernel;
using MediatR;

namespace Ale_Codex.DidattikoGreenApp.Application.Carts.Commands.AddCart
{
    public class AddCartCommandHandler(ICartRepository CartRepository, IUnitOfWork UnitOfWork): IRequestHandler<AddCartCommand, Result<Guid>>
    {
        public async Task<Result<Guid>> Handle(AddCartCommand command, CancellationToken cancellation)
        {
            var duplicate = await CartRepository.GetByUserIdAsync(command.UserId);
            if(duplicate != null)
            {
                return Result.Failure<Guid>(Error.StatusConflict("AddCart", "Already exists a cart with same user id"));
            }
            var cartResult = Cart.Create(command.UserId);
            if (cartResult.IsFailure)
            {
                return Result.Failure<Guid>(cartResult.Error);
            }

            CartRepository.Add(cartResult.Value);
            await UnitOfWork.SaveChangesAsync(cancellation);

            return Result.Success(cartResult.Value.Id);
        }
    }
}
