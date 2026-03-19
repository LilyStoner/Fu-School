using System;
using System.Collections.Generic;

namespace Fu_School.Models;

public partial class User
{
    public int UserId { get; set; }

    public string Phone { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? FullName { get; set; }

    public string? Email { get; set; }

    public string? AvatarUrl { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();

    public virtual ICollection<ClassStudent> ClassStudents { get; set; } = new List<ClassStudent>();

    public virtual ICollection<Class> HomeRoomClasses { get; set; } = new List<Class>();

    public virtual ICollection<Assignment> TeacherAssignments { get; set; } = new List<Assignment>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual ICollection<StudentParent> Students { get; set; } = new List<StudentParent>();
    public virtual ICollection<StudentParent> Parents { get; set; } = new List<StudentParent>();
}
