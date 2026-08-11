using System;
using System.Collections.Generic;
using System.Linq;
using GymManagementSystem.Models;

namespace GymManagementSystem.Services
{
    public class ClassService
    {
        private readonly ApplicationDbContext _context;

        public ClassService(ApplicationDbContext context)
        {
            _context = context;
        }

        public Class CreateClass(string name, DateTime schedule, int capacity)
        {
            var gymClass = new Class { Name = name, Schedule = schedule, Capacity = capacity, BookedSlots = 0 };
            _context.Classes.Add(gymClass);
            _context.SaveChanges();
            return gymClass;
        }

        public Class GetClass(int id)
        {
            return _context.Classes.FirstOrDefault(c => c.Id == id);
        }

        public int GetAvailableCapacity(int classId)
        {
            var gymClass = GetClass(classId);
            if (gymClass == null) return 0;
            return gymClass.Capacity - gymClass.BookedSlots;
        }

        public void UpdateClass(Class gymClass)
        {
            _context.Classes.Update(gymClass);
            _context.SaveChanges();
        }
    }
}