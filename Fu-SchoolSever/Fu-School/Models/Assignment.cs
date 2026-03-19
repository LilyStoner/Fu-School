using System;

namespace Fu_School.Models;

public partial class Assignment
{
    public int AssignmentId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public int? SubjectId { get; set; }

    public int? ClassId { get; set; }

    public int? TeacherId { get; set; }

    public DateOnly? DueDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public virtual Subject? Subject { get; set; }

    public virtual Class? Class { get; set; }

    public virtual User? Teacher { get; set; }
}
