using System;
using System.Collections.Generic;

namespace Fu_School.Models;

public partial class Attendance
{
    public int AttendanceId { get; set; }

    public int? ScheduleId { get; set; }

    public int? UserId { get; set; }  // Direct link to student

    public string? Status { get; set; } // Present, Absent, Late, Excused

    public string? Note { get; set; }

    public DateTime? UpdateTime { get; set; }

    public virtual Schedule? Schedule { get; set; }

    public virtual User? User { get; set; }
}
