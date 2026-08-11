using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GymManagementSystem.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/bookings")]
    public class BookingController : ControllerBase
    {
        private static List<Booking> bookings = new List<Booking>();

        // Book a class
        [HttpPost]
        public ActionResult<Booking> BookClass([FromBody] Booking bookingRequest)
        {
            bookings.Add(bookingRequest);
            return CreatedAtAction(nameof(GetBookings), new { id = bookingRequest.Id }, bookingRequest);
        }

        // Get bookings
        [HttpGet]
        public ActionResult<List<Booking>> GetBookings()
        {
            return Ok(bookings);
        }

        // Cancel booking
        [HttpDelete("{id}")]
        public IActionResult CancelBooking(int id)
        {
            var booking = bookings.FirstOrDefault(b => b.Id == id);
            if (booking == null)
            {
                return NotFound();
            }
            bookings.Remove(booking);
            return NoContent();
        }
    }

    public class Booking
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public string UserId { get; set; }
        public string BookingTime { get; set; }
    }
}