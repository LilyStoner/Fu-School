namespace Fu_School.Models.DTOs
{
    public class ClassDto
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; } = null!;
        public string? GradeLevel { get; set; }
        public string? HomeRoomTeacherName { get; set; }
        public int StudentCount { get; set; }
    }

    public class ClassStudentDto
    {
        public int UserId { get; set; }
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
    }
}
