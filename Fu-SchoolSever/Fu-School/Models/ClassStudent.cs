namespace Fu_School.Models;

// Join table: which students belong to which class
public partial class ClassStudent
{
    public int ClassId { get; set; }
    public int UserId { get; set; }

    public virtual Class Class { get; set; } = null!;
    public virtual User User { get; set; } = null!;
}
