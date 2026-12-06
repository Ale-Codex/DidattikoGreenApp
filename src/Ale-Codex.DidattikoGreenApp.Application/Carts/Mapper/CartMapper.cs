using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Carts;
using Ale_Codex.DidattikoGreenApp.Application.Carts.Dto;
using Ale_Codex.DidattikoGreenApp.Application.Shared.Mapper;

namespace Ale_Codex.DidattikoGreenApp.Application.Carts.Mapper
{
    public static class CartMapper
    {
        public static CartItemDto ToDto(this CartItem item) =>
            new(
                item.Id,
                item.BookId,
                item.SellerId,
                item.BookTitle,
                item.Price.Amount,
                item.MainPhoto.Value,
                item.Impact.ToDto());

        public static CartDto ToDto(this Cart cart) =>
            new(
                cart.Id,
                cart.UserId,
                cart.Items.Select(i => i.ToDto()).ToList().AsReadOnly(),
                cart.Items.Count,
                cart.TotalPrice.Amount,
                cart.TotalImpact.ToDto());
    }
}
