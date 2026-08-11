using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GymManagementSystem.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/classes")]
    public class ClassController : ControllerBase
    {
        private static List<Class> classes = new List<Class>();

        // Create a class
        [HttpPost]
        public ActionResult<Class> CreateClass([FromBody] Class classRequest)
        {
            classes.Add(classRequest);
            return CreatedAtAction(nameof(GetClassSchedule), new { id = classRequest.Id }, classRequest);
        }

        // Get class schedules
        [HttpGet]
        public ActionResult<List<Class>> GetClassSchedule()
        {
            return Ok(classes);
        }
    }

    public class Class
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Capacity { get; set; }
        public string Schedule { get; set; }
    }
}