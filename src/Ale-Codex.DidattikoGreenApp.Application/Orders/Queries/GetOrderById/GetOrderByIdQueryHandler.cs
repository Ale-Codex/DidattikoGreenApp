using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Orders;
using Ale_Codex.DidattikoGreen.SharedKernel;
using Ale_Codex.DidattikoGreenApp.Application.Orders.Dto;
using Ale_Codex.DidattikoGreenApp.Application.Orders.Mapper;
using MediatR;

namespace Ale_Codex.DidattikoGreenApp.Application.Orders.Queries.GetOrderById
{
    public sealed class GetOrderByIdQueryHandler(IOrderRepository orderRepository): IRequestHandler<GetOrderByIdQuery, Result<OrderDto>>
    {
        public async Task<Result<OrderDto>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var order = await orderRepository.GetByIdAsync(request.OrderId, cancellationToken);
            if (order is null)
                return Result.Failure<OrderDto>(Error.NotFound("Order.NotFound", "The specified order was not found."));

            return Result.Success(order.ToDto());
        }
    }
}
