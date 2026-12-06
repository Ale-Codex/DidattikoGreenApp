using System;
using System.Collections.Generic;
using System.Text;

namespace Ale_Codex.DidattikoGreenApp.Application.Shared.Dto
{
    public record EnvironmentalImpactDto(
    double Co2SavedKg,
    double WaterSavedLiters,
    double PaperSavedGrams);
}
