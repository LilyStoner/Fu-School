using System;

namespace Fu_School.Models;

public class StudentParent
{
    public int StudentId { get; set; }
    public int ParentId { get; set; }

    public virtual User Student { get; set; } = null!;
    public virtual User Parent { get; set; } = null!;
}
