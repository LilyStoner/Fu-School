using System;

namespace Fu_School.Models;

public partial class ExamSchedule
{
    public int ExamScheduleId { get; set; }

    public int? SubjectId { get; set; }

    public int? ClassId { get; set; }

    public int? SemesterId { get; set; }

    public int? SlotId { get; set; }

    public DateOnly ExamDate { get; set; }

    public string? Room { get; set; }

    public string? ExamType { get; set; } // "15-minute", "45-minute", "Semester"

    public virtual Subject? Subject { get; set; }

    public virtual Class? Class { get; set; }

    public virtual Semester? Semester { get; set; }

    public virtual Slot? Slot { get; set; }
}
