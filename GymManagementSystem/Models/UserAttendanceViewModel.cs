namespace GymManagementSystem.Models
{
    public class UserAttendanceViewModel
    {
        public List<Attendance> AttendanceRecords { get; set; } = new();
        public int PresentCount => AttendanceRecords.Count(a => a.IsPresent);
        public int TotalCount => AttendanceRecords.Count;
        public double AttendancePercentage =>
            TotalCount == 0 ? 0 : (double)PresentCount / TotalCount * 100;
    }
}
