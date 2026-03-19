using System.Collections.Generic;

namespace Fu_School.Models;

public partial class Role
{
    public int RoleId { get; set; }

    public string RoleName { get; set; } = null!; // Student, Teacher, Admin, Parent

    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
