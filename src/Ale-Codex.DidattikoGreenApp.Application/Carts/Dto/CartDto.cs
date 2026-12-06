using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreenApp.Application.Shared.Dto;

namespace Ale_Codex.DidattikoGreenApp.Application.Carts.Dto
{
    public record CartDto(
    Guid Id,
    Guid UserId,
    IReadOnlyCollection<CartItemDto> Items,
    int TotalItemsCount,
    decimal TotalPrice,
    EnvironmentalImpactDto TotalImpact);
}
