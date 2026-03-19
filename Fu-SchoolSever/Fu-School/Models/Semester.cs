using System;
using System.Collections.Generic;

namespace Fu_School.Models;

public partial class Semester
{
    public int SemesterId { get; set; }

    public string SemesterName { get; set; } = null!;

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
}
