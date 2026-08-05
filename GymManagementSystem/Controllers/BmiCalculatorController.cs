using GymManagementSystem.Models;
using GymManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Route("bmi-calculator")]
    public class BmiCalculatorController : Controller
    {
        [HttpGet("")]
        public IActionResult Index()
        {
            return View(new BmiCalculatorViewModel());
        }

        [HttpPost("")]
        [ValidateAntiForgeryToken]
        public IActionResult Index(BmiCalculatorViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.Bmi = BmiCalculator.Calculate(model.HeightCm!.Value, model.WeightKg!.Value);
            model.Category = BmiCalculator.GetCategory(model.Bmi.Value);

            return View(model);
        }
    }
}
