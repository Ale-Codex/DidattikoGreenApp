using System;
using System.Collections.Generic;
using System.Text;

namespace Ale_Codex.DidattikoGreenApp.Application.Shared.Dto
{
    public record EnvironmentalImpactDto(
    decimal Co2SavedKg,
    decimal WaterSavedLiters,
    decimal TreesSaved);
}
