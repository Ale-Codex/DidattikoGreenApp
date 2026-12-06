using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreenApp.Application.Shared.Dto;

namespace Ale_Codex.DidattikoGreenApp.Application.Orders.Dto
{
    public record OrderItemDto(
    Guid Id,
    Guid BookId,
    Guid SellerId,
    string BookTitle,
    decimal Price,
    string MainPhotoUrl);
}
