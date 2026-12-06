using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Orders;
using Ale_Codex.DidattikoGreen.SharedKernel;
using Ale_Codex.DidattikoGreenApp.Application.Orders.Dto;
using MediatR;

namespace Ale_Codex.DidattikoGreenApp.Application.Orders.Queries.GetOrdersByCustomer
{
    public sealed record GetOrdersByCustomerQuery(
        Guid CustomerId,
        OrderStatus? Status = null) 
    : IRequest<Result<IReadOnlyCollection<OrderDto>>>;
}
