using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Models
{
    public class Attendance
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ClassId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public bool IsPresent { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        public User User { get; set; } = null!;
        public GymClass GymClass { get; set; } = null!;
    }
}
