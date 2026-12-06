using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Shared;
using Ale_Codex.DidattikoGreenApp.Application.Shared.Dto;

namespace Ale_Codex.DidattikoGreenApp.Application.Shared.Mapper
{
    public static class SharedMapper
    {
        public static EnvironmentalImpactDto ToDto(this EnvironmentalImpact impact) =>
            new(
                impact.Co2SavedKg,
                impact.WaterSavedLiters,
                impact.TreesSaved);
    }
}
