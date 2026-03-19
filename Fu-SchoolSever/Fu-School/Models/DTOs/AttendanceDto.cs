namespace Fu_School.Models.DTOs
{
    public class AttendanceDto
    {
        public int AttendanceId { get; set; }
        public string? Status { get; set; } // Present, Absent, Late, Excused
        public string? Note { get; set; }
        public DateTime? UpdateTime { get; set; }
        public DateOnly Date { get; set; }
        public SubjectDto? Subject { get; set; }
        public SlotDto? Slot { get; set; }
        public string? Room { get; set; }
    }

    public class AttendanceSummaryDto
    {
        public int Total { get; set; }
        public int Present { get; set; }
        public int Absent { get; set; }
        public int Late { get; set; }
        public int Excused { get; set; }
        public double AttendanceRate { get; set; } // percentage
    }
}
