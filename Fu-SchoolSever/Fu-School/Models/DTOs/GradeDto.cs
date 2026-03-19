namespace Fu_School.Models.DTOs
{
    public class GradeDto
    {
        public int GradeId { get; set; }
        public decimal? AverageScore { get; set; }
        public string? Status { get; set; }
        
        public SubjectDto? Subject { get; set; }
        public SemesterDto? Semester { get; set; }
    }

    public class SemesterDto
    {
        public int SemesterId { get; set; }
        public string SemesterName { get; set; } = null!;
        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
    }
}