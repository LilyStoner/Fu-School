using System.Collections.Generic;

namespace Fu_School.Models;

public partial class Class
{
    public int ClassId { get; set; }

    public string ClassName { get; set; } = null!; // e.g. 12A1

    public string? GradeLevel { get; set; } // "10", "11", "12"

    public int? HomeRoomTeacherId { get; set; }

    public int? SemesterId { get; set; }

    public virtual User? HomeRoomTeacher { get; set; }

    public virtual Semester? Semester { get; set; }

    public virtual ICollection<ClassStudent> ClassStudents { get; set; } = new List<ClassStudent>();

    public virtual ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();

    public virtual ICollection<ExamSchedule> ExamSchedules { get; set; } = new List<ExamSchedule>();
}
