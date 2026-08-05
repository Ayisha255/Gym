namespace GymManagementSystem.Services
{
    public static class BmiCalculator
    {
        public static decimal Calculate(decimal heightCm, decimal weightKg)
        {
            if (heightCm <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(heightCm), "Height must be greater than zero.");
            }

            if (weightKg <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(weightKg), "Weight must be greater than zero.");
            }

            var heightMeters = heightCm / 100m;
            return Math.Round(weightKg / (heightMeters * heightMeters), 1, MidpointRounding.AwayFromZero);
        }

        public static string GetCategory(decimal bmi)
        {
            if (bmi < 18.5m)
            {
                return "Underweight";
            }

            if (bmi < 25.0m)
            {
                return "Normal weight";
            }

            if (bmi < 30.0m)
            {
                return "Overweight";
            }

            return "Obese";
        }
    }
}
