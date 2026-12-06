using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Orders;
using Ale_Codex.DidattikoGreen.Domain.Orders.Value_Objects;
using Ale_Codex.DidattikoGreenApp.Application.Orders.Dto;

namespace Ale_Codex.DidattikoGreenApp.Application.Orders.Mapper
{
    public static class OrderMapper
    {
        public static PaymentDetailsDto ToDto(this PaymentDetails details) =>
            new(
                details.PaymentMethod.ToString(),
                details.Description,
                details.GreenTokensUsed);

        public static OrderItemDto ToDto(this OrderItem item) =>
            new(
                item.Id,
                item.BookId,
                item.SellerId,
                item.BookTitle,
                item.Price.Amount,
                item.MainPhoto.Value);

        public static OrderDto ToDto(this Order order) =>
            new(
                order.Id,
                order.CustomerId,
                order.Date,
                order.PaymentDetails.ToDto(),
                order.TotalPrice.Amount,
                order.Status.ToString(),
                order.Items.Select(i => i.ToDto()).ToList().AsReadOnly());
    }
}
