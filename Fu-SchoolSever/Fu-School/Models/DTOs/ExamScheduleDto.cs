namespace Fu_School.Models.DTOs
{
    public class ExamScheduleDto
    {
        public int ExamScheduleId { get; set; }
        public DateOnly ExamDate { get; set; }
        public string? Room { get; set; }
        public string? ExamType { get; set; }
        public SubjectDto? Subject { get; set; }
        public SlotDto? Slot { get; set; }
        public string? ClassName { get; set; }
    }
}
