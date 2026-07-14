using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Models
{
    public class AttendanceMarkingViewModel
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime AttendanceDate { get; set; } = DateTime.Today;

        public List<AttendanceEntryViewModel> Attendees { get; set; } = new();
    }

    public class AttendanceEntryViewModel
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public bool IsPresent { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
