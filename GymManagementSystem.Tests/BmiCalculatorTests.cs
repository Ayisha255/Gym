using GymManagementSystem.Services;
using Xunit;

namespace GymManagementSystem.Tests
{
    public class BmiCalculatorTests
    {
        [Theory]
        [InlineData(180, 75, 23.1)]
        [InlineData(170, 50, 17.3)]
        [InlineData(160, 70, 27.3)]
        [InlineData(165, 95, 34.9)]
        public void Calculate_ReturnsBmiRoundedToOneDecimal(decimal heightCm, decimal weightKg, decimal expected)
        {
            Assert.Equal(expected, BmiCalculator.Calculate(heightCm, weightKg));
        }

        [Theory]
        [InlineData(0, 70)]
        [InlineData(-180, 70)]
        [InlineData(180, 0)]
        [InlineData(180, -70)]
        public void Calculate_ThrowsForNonPositiveInputs(decimal heightCm, decimal weightKg)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => BmiCalculator.Calculate(heightCm, weightKg));
        }

        [Theory]
        [InlineData(15.0, "Underweight")]
        [InlineData(18.4, "Underweight")]
        [InlineData(18.5, "Normal weight")]
        [InlineData(24.9, "Normal weight")]
        [InlineData(25.0, "Overweight")]
        [InlineData(29.9, "Overweight")]
        [InlineData(30.0, "Obese")]
        [InlineData(45.2, "Obese")]
        public void GetCategory_ReturnsExpectedCategory(decimal bmi, string expected)
        {
            Assert.Equal(expected, BmiCalculator.GetCategory(bmi));
        }
    }
}
