using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.SharedKernel;

namespace Ale_Codex.DidattikoGreen.Domain.Shared
{
    public sealed record EnvironmentalImpact
    {
        private const decimal Co2KgPerPage = 0.0043m;
        private const decimal WaterLitersPerPage = 0.115m;
        private const decimal Co2KgPerTreeYear = 22m;
        private const int DefaultBookPages = 350;
        public decimal Co2SavedKg { get; }
        public decimal WaterSavedLiters { get; }
        public decimal TreesSaved => Math.Round(Co2SavedKg / Co2KgPerTreeYear, 4);
        public static EnvironmentalImpact Zero => new(0m, 0m);

        private EnvironmentalImpact() { }

        private EnvironmentalImpact(decimal co2SavedKg, decimal waterSavedLiters)
        {
            Co2SavedKg = Math.Round(co2SavedKg, 2);
            WaterSavedLiters = Math.Round(waterSavedLiters, 2);
        }

        public static Result<EnvironmentalImpact> Create(decimal co2SavedKg, decimal waterSavedLiters)
        {
            if (co2SavedKg < 0)
                return Result.Failure<EnvironmentalImpact>(Error.Validation("EnvironmentalImpact.Co2", "CO2 saved cannot be negative."));

            if (waterSavedLiters < 0)
                return Result.Failure<EnvironmentalImpact>(Error.Validation("EnvironmentalImpact.Water", "Water saved cannot be negative."));

            return Result.Success(new EnvironmentalImpact(co2SavedKg, waterSavedLiters));
        }

        public static Result<EnvironmentalImpact> FromPages(int pageCount)
        {
            if (pageCount <= 0)
                return Result.Failure<EnvironmentalImpact>(Error.Validation("EnvironmentalImpact.Pages", "Page count must be greater than zero."));

            var co2 = pageCount * Co2KgPerPage;
            var water = pageCount * WaterLitersPerPage;

            return Result.Success(new EnvironmentalImpact(co2, water));
        }

        public static EnvironmentalImpact ForStandardBook() => new (DefaultBookPages * Co2KgPerPage, DefaultBookPages * WaterLitersPerPage);

        public static EnvironmentalImpact operator +(EnvironmentalImpact left, EnvironmentalImpact right)
        {
            if (left is null) return right ?? Zero;
            if (right is null) return left;

            return new EnvironmentalImpact(left.Co2SavedKg + right.Co2SavedKg, left.WaterSavedLiters + right.WaterSavedLiters);
        }

        public override string ToString() => $"{Co2SavedKg:0.##} kg CO2 | {WaterSavedLiters:0.##} L H2O";
    }
}
