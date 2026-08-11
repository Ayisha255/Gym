using System;
using System.Collections.Generic;
using GymManagementSystem.Models;

namespace GymManagementSystem.Services
{
    public class BookingService
    {
        private readonly ApplicationDbContext _context;
        private readonly ClassService _classService;

        public BookingService(ApplicationDbContext context, ClassService classService)
        {
            _context = context;
            _classService = classService;
        }

        public Booking CreateBooking(int classId, string userId)
        {
            var availableCapacity = _classService.GetAvailableCapacity(classId);
            if (availableCapacity <= 0)
            {
                throw new InvalidOperationException("No available slots for this class.");
            }
            var booking = new Booking { ClassId = classId, UserId = userId, BookingDate = DateTime.Now };
            _context.Bookings.Add(booking);
            _classService.UpdateClass(_context.Classes.Find(classId));
            _context.SaveChanges();
            return booking;
        }

        public void CancelBooking(int bookingId)
        {
            var booking = _context.Bookings.Find(bookingId);
            if (booking == null) throw new InvalidOperationException("Booking not found.");
            _context.Bookings.Remove(booking);
            _context.SaveChanges();
        }
    }
}