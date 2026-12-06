using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreenApp.Application.Shared.Dto;

namespace Ale_Codex.DidattikoGreenApp.Application.Orders.Dto
{
    public record OrderDto(
    Guid Id,
    Guid CustomerId,
    DateTime Date,
    PaymentDetailsDto PaymentDetails,
    decimal TotalPrice,
    string Status,
    IReadOnlyCollection<OrderItemDto> Items);
}
