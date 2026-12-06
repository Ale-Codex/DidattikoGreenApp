using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Orders;
using Ale_Codex.DidattikoGreen.SharedKernel;
using Ale_Codex.DidattikoGreenApp.Application.Orders.Dto;
using Ale_Codex.DidattikoGreenApp.Application.Orders.Mapper;
using MediatR;

namespace Ale_Codex.DidattikoGreenApp.Application.Orders.Queries.GetOrdersBySeller
{
    public sealed class GetOrdersBySellerQueryHandler(IOrderRepository orderRepository): IRequestHandler<GetOrdersBySellerQuery, Result<IReadOnlyCollection<OrderDto>>>
    {
        public async Task<Result<IReadOnlyCollection<OrderDto>>> Handle(GetOrdersBySellerQuery request,CancellationToken cancellationToken)
        {
            var orders = await orderRepository.GetAllBySellerIdAsync(request.SellerId, cancellationToken);

            var filtered = request.Status.HasValue
                ? orders.Where(o => o.Status == request.Status.Value)
                : orders;

            IReadOnlyCollection<OrderDto> dtos = filtered.Select(o => o.ToDto()).ToList().AsReadOnly();
            return Result.Success(dtos);
        }
    }
}
