using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.SharedKernel;
using Ale_Codex.DidattikoGreenApp.Application.Orders.Dto;
using MediatR;

namespace Ale_Codex.DidattikoGreenApp.Application.Orders.Queries.GetOrderByBookId
{
    public sealed record GetOrderByBookIdQuery(Guid BookId) : IRequest<Result<OrderDto>>;
}
