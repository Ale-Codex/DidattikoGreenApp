using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Orders;
using Ale_Codex.DidattikoGreen.SharedKernel;
using Ale_Codex.DidattikoGreenApp.Application.Orders.Dto;
using Ale_Codex.DidattikoGreenApp.Application.Orders.Mapper;
using MediatR;

namespace Ale_Codex.DidattikoGreenApp.Application.Orders.Queries.GetOrderByBookId
{
    public sealed class GetOrderByBookIdQueryHandler(IOrderRepository orderRepository): IRequestHandler<GetOrderByBookIdQuery, Result<OrderDto>>
    {
        public async Task<Result<OrderDto>> Handle(GetOrderByBookIdQuery request,CancellationToken cancellationToken)
        {
            var order = await orderRepository.GetByBookIdAsync(request.BookId, cancellationToken);
            if (order is null)
                return Result.Failure<OrderDto>(Error.NotFound("Order.NotFound", "No order found for the specified book."));

            return Result.Success(order.ToDto());
        }
    }
}
