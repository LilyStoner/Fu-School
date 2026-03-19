using System;
using System.Collections.Generic;

namespace Fu_School.Models;

public partial class Schedule
{
    public int ScheduleId { get; set; }

    public int? UserId { get; set; }
    public int? TeacherId { get; set; }
    public int? ClassId { get; set; }

    public int? SubjectId { get; set; }

    public int? SlotId { get; set; }

    public DateOnly Date { get; set; }

    public string? Room { get; set; }

    public bool? IsOnline { get; set; }

    public string? MeetUrl { get; set; }

    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    public virtual Slot? Slot { get; set; }

    public virtual Subject? Subject { get; set; }

    public virtual User? User { get; set; }
    public virtual User? Teacher { get; set; }
    public virtual Class? Class { get; set; }
}
