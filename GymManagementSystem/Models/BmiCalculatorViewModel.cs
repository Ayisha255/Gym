using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Models
{
    public class BmiCalculatorViewModel
    {
        [Required(ErrorMessage = "Height is required.")]
        [Range(50, 300, ErrorMessage = "Height must be between 50 and 300 cm.")]
        [Display(Name = "Height (cm)")]
        public decimal? HeightCm { get; set; }

        [Required(ErrorMessage = "Weight is required.")]
        [Range(10, 500, ErrorMessage = "Weight must be between 10 and 500 kg.")]
        [Display(Name = "Weight (kg)")]
        public decimal? WeightKg { get; set; }

        public decimal? Bmi { get; set; }

        public string? Category { get; set; }
    }
}
