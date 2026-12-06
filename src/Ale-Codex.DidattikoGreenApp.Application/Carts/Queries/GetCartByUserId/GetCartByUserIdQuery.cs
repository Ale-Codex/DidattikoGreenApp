using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.SharedKernel;
using Ale_Codex.DidattikoGreenApp.Application.Carts.Dto;
using MediatR;

namespace Ale_Codex.DidattikoGreenApp.Application.Carts.Queries.GetCartByUserId
{
    public sealed record GetCartByUserIdQuery(Guid UserId) : IRequest<Result<CartDto>>;
}
