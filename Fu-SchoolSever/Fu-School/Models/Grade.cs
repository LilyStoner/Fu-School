using System;
using System.Collections.Generic;

namespace Fu_School.Models;

public partial class Grade
{
    public int GradeId { get; set; }

    public int? UserId { get; set; }

    public int? SubjectId { get; set; }

    public int? SemesterId { get; set; }

    public decimal? AverageScore { get; set; }

    public string? Status { get; set; }

    public virtual Semester? Semester { get; set; }

    public virtual Subject? Subject { get; set; }

    public virtual User? User { get; set; }
}
