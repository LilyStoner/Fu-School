namespace Fu_School.Models.DTOs
{
    public class AssignmentDto
    {
        public int AssignmentId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public DateOnly? DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public SubjectDto? Subject { get; set; }
        public string? TeacherName { get; set; }
    }
}
