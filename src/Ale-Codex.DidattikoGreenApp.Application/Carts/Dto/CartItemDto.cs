using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreenApp.Application.Shared.Dto;

namespace Ale_Codex.DidattikoGreenApp.Application.Carts.Dto
{
    public record CartItemDto(
    Guid Id,
    Guid BookId,
    Guid SellerId,
    string BookTitle,
    decimal Price,
    string MainPhotoUrl,
    EnvironmentalImpactDto Impact);
}
