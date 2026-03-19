using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Fu_School.Models;

public partial class FuSchoolContext : DbContext
{
    public FuSchoolContext()
    {
    }

    public FuSchoolContext(DbContextOptions<FuSchoolContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Attendance> Attendances { get; set; }
    public virtual DbSet<Grade> Grades { get; set; }
    public virtual DbSet<News> News { get; set; }
    public virtual DbSet<Schedule> Schedules { get; set; }
    public virtual DbSet<Semester> Semesters { get; set; }
    public virtual DbSet<Slot> Slots { get; set; }
    public virtual DbSet<Subject> Subjects { get; set; }
    public virtual DbSet<User> Users { get; set; }
    public virtual DbSet<StudentParent> StudentParents { get; set; }

    // New tables
    public virtual DbSet<Role> Roles { get; set; }
    public virtual DbSet<UserRole> UserRoles { get; set; }
    public virtual DbSet<Class> Classes { get; set; }
    public virtual DbSet<ClassStudent> ClassStudents { get; set; }
    public virtual DbSet<Notification> Notifications { get; set; }
    public virtual DbSet<Assignment> Assignments { get; set; }
    public virtual DbSet<ExamSchedule> ExamSchedules { get; set; }
    public virtual DbSet<TuitionPayment> TuitionPayments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.HasKey(e => e.AttendanceId);
            entity.ToTable("Attendance");
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.Note).HasMaxLength(500);
            entity.Property(e => e.UpdateTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.HasOne(d => d.Schedule).WithMany(p => p.Attendances)
                .HasForeignKey(d => d.ScheduleId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(d => d.User).WithMany()
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasKey(e => e.GradeId);
            entity.Property(e => e.AverageScore).HasColumnType("decimal(4, 2)");
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.HasOne(d => d.Semester).WithMany(p => p.Grades)
                .HasForeignKey(d => d.SemesterId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(d => d.Subject).WithMany(p => p.Grades)
                .HasForeignKey(d => d.SubjectId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(d => d.User).WithMany(p => p.Grades)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<News>(entity =>
        {
            entity.HasKey(e => e.NewsId);
            entity.Property(e => e.PublishDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Title).HasMaxLength(200);
        });

        modelBuilder.Entity<Schedule>(entity =>
        {
            entity.HasKey(e => e.ScheduleId);
            entity.Property(e => e.IsOnline).HasDefaultValue(false);
            entity.Property(e => e.Room).HasMaxLength(50);
            entity.HasOne(d => d.Slot).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.SlotId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(d => d.Subject).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.SubjectId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(d => d.User).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(d => d.Teacher).WithMany()
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.NoAction);
            entity.HasOne(d => d.Class).WithMany()
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Semester>(entity =>
        {
            entity.HasKey(e => e.SemesterId);
            entity.Property(e => e.SemesterName).HasMaxLength(50);
        });

        modelBuilder.Entity<Slot>(entity =>
        {
            entity.HasKey(e => e.SlotId);
            entity.Property(e => e.SlotId).ValueGeneratedNever();
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.SubjectId);
            entity.HasIndex(e => e.SubjectCode).IsUnique();
            entity.Property(e => e.SubjectCode).HasMaxLength(20);
            entity.Property(e => e.SubjectName).HasMaxLength(200);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId);
            entity.HasIndex(e => e.Phone).IsUnique();
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(15);
            entity.Property(e => e.AvatarUrl).HasMaxLength(500);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        // Roles
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId);
            entity.Property(e => e.RoleName).HasMaxLength(50);
            entity.HasIndex(e => e.RoleName).IsUnique();
        });

        // UserRole (many-to-many join table)
        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.RoleId });
            entity.HasOne(e => e.User).WithMany(u => u.UserRoles)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Role).WithMany(r => r.UserRoles)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Class
        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(e => e.ClassId);
            entity.Property(e => e.ClassName).HasMaxLength(20);
            entity.Property(e => e.GradeLevel).HasMaxLength(5);
            entity.HasOne(e => e.HomeRoomTeacher).WithMany(u => u.HomeRoomClasses)
                .HasForeignKey(e => e.HomeRoomTeacherId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Semester).WithMany()
                .HasForeignKey(e => e.SemesterId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // ClassStudent (many-to-many join)
        modelBuilder.Entity<ClassStudent>(entity =>
        {
            entity.HasKey(e => new { e.ClassId, e.UserId });
            entity.HasOne(e => e.Class).WithMany(c => c.ClassStudents)
                .HasForeignKey(e => e.ClassId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.User).WithMany(u => u.ClassStudents)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Notification
        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.NotificationId);
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.Type).HasMaxLength(50);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.HasOne(e => e.User).WithMany(u => u.Notifications)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Assignment
        modelBuilder.Entity<Assignment>(entity =>
        {
            entity.HasKey(e => e.AssignmentId);
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.HasOne(e => e.Subject).WithMany()
                .HasForeignKey(e => e.SubjectId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Class).WithMany(c => c.Assignments)
                .HasForeignKey(e => e.ClassId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Teacher).WithMany(u => u.TeacherAssignments)
                .HasForeignKey(e => e.TeacherId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // ExamSchedule
        modelBuilder.Entity<ExamSchedule>(entity =>
        {
            entity.HasKey(e => e.ExamScheduleId);
            entity.Property(e => e.Room).HasMaxLength(50);
            entity.Property(e => e.ExamType).HasMaxLength(50);
            entity.HasOne(e => e.Subject).WithMany()
                .HasForeignKey(e => e.SubjectId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Class).WithMany(c => c.ExamSchedules)
                .HasForeignKey(e => e.ClassId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Semester).WithMany()
                .HasForeignKey(e => e.SemesterId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Slot).WithMany()
                .HasForeignKey(e => e.SlotId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // TuitionPayment
        modelBuilder.Entity<TuitionPayment>(entity =>
        {
            entity.HasKey(e => e.PaymentId);
            entity.Property(e => e.Amount).HasColumnType("decimal(12, 0)");
            entity.Property(e => e.PaidAmount).HasColumnType("decimal(12, 0)");
            entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("Unpaid");
            entity.Property(e => e.PaymentMethod).HasMaxLength(50);
            entity.Property(e => e.TransactionCode).HasMaxLength(100);
            entity.Property(e => e.DueDate).HasColumnType("datetime");
            entity.Property(e => e.PaidDate).HasColumnType("datetime");
            entity.Property(e => e.Note).HasMaxLength(500);
            entity.HasOne(e => e.User).WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Semester).WithMany()
                .HasForeignKey(e => e.SemesterId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // StudentParent
        modelBuilder.Entity<StudentParent>(entity =>
        {
            entity.HasKey(e => new { e.StudentId, e.ParentId });
            entity.HasOne(e => e.Student).WithMany(u => u.Parents)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Parent).WithMany(u => u.Students)
                .HasForeignKey(e => e.ParentId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
