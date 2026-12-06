using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Shared;
using Ale_Codex.DidattikoGreen.SharedKernel;
using FluentAssertions;

namespace Ale_Codex.DidattikoGreenApp.DomainTests.Shared
{
    public class EnvironmentalImpactTests
    {
        [Fact]
        public void Create_WithValidValues_ShouldRoundAndCalculateTreesSaved()
        {
            var result = EnvironmentalImpact.Create(22.004m, 115.678m);

            result.IsSuccess.Should().BeTrue();
            result.Value.Co2SavedKg.Should().Be(22.00m);
            result.Value.WaterSavedLiters.Should().Be(115.68m);
            result.Value.TreesSaved.Should().Be(1.0000m);
        }

        [Fact]
        public void Create_WithNegativeCo2_ShouldFail()
        {
            var result = EnvironmentalImpact.Create(-0.1m, 10m);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("EnvironmentalImpact.Co2");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void Create_WithNegativeWater_ShouldFail()
        {
            var result = EnvironmentalImpact.Create(10m, -1m);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("EnvironmentalImpact.Water");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void FromPages_WithPositivePages_ShouldCalculateCo2AndWater()
        {
            var result = EnvironmentalImpact.FromPages(100);

            result.IsSuccess.Should().BeTrue();
            result.Value.Co2SavedKg.Should().Be(0.43m);
            result.Value.WaterSavedLiters.Should().Be(11.50m);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-50)]
        public void FromPages_WithZeroOrNegativePages_ShouldFail(int invalidPages)
        {
            var result = EnvironmentalImpact.FromPages(invalidPages);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("EnvironmentalImpact.Pages");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void ForStandardBook_ShouldUseDefault350Pages()
        {
            var impact = EnvironmentalImpact.ForStandardBook();

            impact.Co2SavedKg.Should().Be(1.50m);
            impact.WaterSavedLiters.Should().Be(40.25m);
        }

        [Fact]
        public void AdditionOperator_ShouldSumTwoImpactsAndHandleNulls()
        {
            var first = EnvironmentalImpact.Create(1.50m, 20.00m).Value;
            var second = EnvironmentalImpact.Create(2.25m, 30.50m).Value;

            var sum = first + second;
            var sumWithNullRight = first + null!;
            var sumWithNullLeft = null! + first;
            var sumBothNull = (EnvironmentalImpact)null! + null!;

            sum.Co2SavedKg.Should().Be(3.75m);
            sum.WaterSavedLiters.Should().Be(50.50m);
            sumWithNullRight.Should().Be(first);
            sumWithNullLeft.Should().Be(first);
            sumBothNull.Should().Be(EnvironmentalImpact.Zero);
        }

        [Fact]
        public void ToString_ShouldFormatCo2AndWaterCorrectly()
        {
            var impact = EnvironmentalImpact.Create(1.5m, 40.25m).Value;

            impact.ToString().Should().Be("1,5 kg CO2 | 40,25 L H2O");
        }
    }
}
