namespace Fu_School.Models.DTOs
{
    public class ScheduleDto
    {
        public int ScheduleId { get; set; }
        public DateOnly Date { get; set; }
        public string? Room { get; set; }
        public bool? IsOnline { get; set; }
        public string? MeetUrl { get; set; }
        
        public SubjectDto? Subject { get; set; }
        public SlotDto? Slot { get; set; }
        public string? StudentName { get; set; }
        public int? ClassId { get; set; }
        public string? ClassName { get; set; }
    }

    public class SubjectDto
    {
        public int SubjectId { get; set; }
        public string SubjectCode { get; set; } = null!;
        public string SubjectName { get; set; } = null!;
    }

    public class SlotDto
    {
        public int SlotId { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
    }
}