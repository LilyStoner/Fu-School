using System;

namespace Fu_School.Models;

public partial class Notification
{
    public int NotificationId { get; set; }

    public int? UserId { get; set; } // null = broadcast to all

    public string Title { get; set; } = null!;

    public string? Content { get; set; }

    public string? Type { get; set; } // "Info", "Warning", "Assignment", "Exam", "Grade"

    public bool IsRead { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public virtual User? User { get; set; }
}
