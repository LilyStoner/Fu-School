using Fu_School.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fu_School.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SeedController : ControllerBase
    {
        private readonly FuSchoolContext _context;

        public SeedController(FuSchoolContext context)
        {
            _context = context;
        }

        [HttpPost("seed-data")]
        public async Task<ActionResult> SeedData()
        {
            try
            {
                if (await _context.Users.AnyAsync())
                    return BadRequest("Du lieu da ton tai. Vui long goi /clear-data truoc.");

                using var transaction = await _context.Database.BeginTransactionAsync();

                // ========== ROLES ==========
                var roleStudent = new Role { RoleName = "Student" };
                var roleTeacher = new Role { RoleName = "Teacher" };
                var roleAdmin = new Role { RoleName = "Admin" };
                var roleParent = new Role { RoleName = "Parent" };
                await _context.Roles.AddRangeAsync(roleStudent, roleTeacher, roleAdmin, roleParent);
                await _context.SaveChangesAsync();

                // ========== USERS ==========
                // Admin
                var admin = new User { Phone = "0900000001", PasswordHash = "admin123", FullName = "Nguyen Van Hieu Truong", Email = "hieupho@truong.edu.vn" };

                // Teachers
                var t1 = new User { Phone = "0900000011", PasswordHash = "teacher123", FullName = "Le Thi Thu Huong", Email = "huong.lt@truong.edu.vn" };
                var t2 = new User { Phone = "0900000012", PasswordHash = "teacher123", FullName = "Pham Van Duc", Email = "duc.pv@truong.edu.vn" };
                var t3 = new User { Phone = "0900000013", PasswordHash = "teacher123", FullName = "Tran Thi Mai", Email = "mai.tt@truong.edu.vn" };
                var t4 = new User { Phone = "0900000014", PasswordHash = "teacher123", FullName = "Nguyen Minh Khoa", Email = "khoa.nm@truong.edu.vn" };
                var t5 = new User { Phone = "0900000015", PasswordHash = "teacher123", FullName = "Hoang Thi Lan", Email = "lan.ht@truong.edu.vn" };

                // Students - Class 12A1
                var s1 = new User { Phone = "0123456789", PasswordHash = "123456", FullName = "Nguyen Van An", Email = "an.nv@hs.edu.vn" };
                var s2 = new User { Phone = "0123456780", PasswordHash = "123456", FullName = "Tran Thi Binh", Email = "binh.tt@hs.edu.vn" };
                var s3 = new User { Phone = "0123456781", PasswordHash = "123456", FullName = "Le Van Cuong", Email = "cuong.lv@hs.edu.vn" };
                var s4 = new User { Phone = "0123456782", PasswordHash = "123456", FullName = "Pham Thi Dung", Email = "dung.pt@hs.edu.vn" };
                var s5 = new User { Phone = "0123456783", PasswordHash = "123456", FullName = "Hoang Van Em", Email = "em.hv@hs.edu.vn" };

                // Students - Class 11B2
                var s6 = new User { Phone = "0123456784", PasswordHash = "123456", FullName = "Vu Thi Phuong", Email = "phuong.vt@hs.edu.vn" };
                var s7 = new User { Phone = "0123456785", PasswordHash = "123456", FullName = "Bui Van Giang", Email = "giang.bv@hs.edu.vn" };
                var s8 = new User { Phone = "0123456786", PasswordHash = "123456", FullName = "Do Thi Hoa", Email = "hoa.dt@hs.edu.vn" };
                var s9 = new User { Phone = "0123456787", PasswordHash = "123456", FullName = "Nguyen Van Hung", Email = "hung.nv@hs.edu.vn" };

                // Students - Class 10C3
                var s10 = new User { Phone = "0123456788", PasswordHash = "123456", FullName = "Tran Van Khanh", Email = "khanh.tv@hs.edu.vn" };
                var s11 = new User { Phone = "0123456790", PasswordHash = "123456", FullName = "Le Thi Lan", Email = "lan.lt@hs.edu.vn" };
                var s12 = new User { Phone = "0123456791", PasswordHash = "123456", FullName = "Pham Van Minh", Email = "minh.pv@hs.edu.vn" };

                // Parents
                var p1 = new User { Phone = "0800000001", PasswordHash = "parent123", FullName = "Nguyen Van Ba (phu huynh An)", Email = "ba.nv@gmail.com" };
                var p2 = new User { Phone = "0800000002", PasswordHash = "parent123", FullName = "Tran Van Cha (phu huynh Binh)", Email = "cha.tv@gmail.com" };
                var p3 = new User { Phone = "0800000003", PasswordHash = "parent123", FullName = "Vu Thi Me (phu huynh Phuong)", Email = "me.vt@gmail.com" };

                await _context.Users.AddRangeAsync(
                    admin,
                    t1, t2, t3, t4, t5,
                    s1, s2, s3, s4, s5, s6, s7, s8, s9, s10, s11, s12,
                    p1, p2, p3
                );
                await _context.SaveChangesAsync();

                // ========== USER ROLES ==========
                var userRoles = new List<UserRole>
                {
                    new UserRole { UserId = admin.UserId, RoleId = roleAdmin.RoleId },
                    new UserRole { UserId = admin.UserId, RoleId = roleTeacher.RoleId }, // Admin also teaches

                    new UserRole { UserId = t1.UserId, RoleId = roleTeacher.RoleId },
                    new UserRole { UserId = t2.UserId, RoleId = roleTeacher.RoleId },
                    new UserRole { UserId = t3.UserId, RoleId = roleTeacher.RoleId },
                    new UserRole { UserId = t4.UserId, RoleId = roleTeacher.RoleId },
                    new UserRole { UserId = t5.UserId, RoleId = roleTeacher.RoleId },

                    new UserRole { UserId = s1.UserId, RoleId = roleStudent.RoleId },
                    new UserRole { UserId = s2.UserId, RoleId = roleStudent.RoleId },
                    new UserRole { UserId = s3.UserId, RoleId = roleStudent.RoleId },
                    new UserRole { UserId = s4.UserId, RoleId = roleStudent.RoleId },
                    new UserRole { UserId = s5.UserId, RoleId = roleStudent.RoleId },
                    new UserRole { UserId = s6.UserId, RoleId = roleStudent.RoleId },
                    new UserRole { UserId = s7.UserId, RoleId = roleStudent.RoleId },
                    new UserRole { UserId = s8.UserId, RoleId = roleStudent.RoleId },
                    new UserRole { UserId = s9.UserId, RoleId = roleStudent.RoleId },
                    new UserRole { UserId = s10.UserId, RoleId = roleStudent.RoleId },
                    new UserRole { UserId = s11.UserId, RoleId = roleStudent.RoleId },
                    new UserRole { UserId = s12.UserId, RoleId = roleStudent.RoleId },

                    new UserRole { UserId = p1.UserId, RoleId = roleParent.RoleId },
                    new UserRole { UserId = p2.UserId, RoleId = roleParent.RoleId },
                    new UserRole { UserId = p3.UserId, RoleId = roleParent.RoleId },
                };
                await _context.UserRoles.AddRangeAsync(userRoles);
                await _context.SaveChangesAsync();

                // ========== STUDENT PARENTS ==========
                var studentParents = new List<StudentParent>
                {
                    new StudentParent { StudentId = s1.UserId, ParentId = p1.UserId },
                    new StudentParent { StudentId = s2.UserId, ParentId = p2.UserId },
                    new StudentParent { StudentId = s3.UserId, ParentId = p1.UserId },
                    new StudentParent { StudentId = s6.UserId, ParentId = p3.UserId },
                };
                await _context.StudentParents.AddRangeAsync(studentParents);
                await _context.SaveChangesAsync();

                // ========== SUBJECTS (High School) ==========
                var subToan = new Subject { SubjectCode = "TOAN", SubjectName = "Toan hoc" };
                var subVat = new Subject { SubjectCode = "VAT", SubjectName = "Vat ly" };
                var subHoa = new Subject { SubjectCode = "HOA", SubjectName = "Hoa hoc" };
                var subVan = new Subject { SubjectCode = "VAN", SubjectName = "Ngu van" };
                var subAnh = new Subject { SubjectCode = "ANH", SubjectName = "Tieng Anh" };
                var subSu = new Subject { SubjectCode = "SU", SubjectName = "Lich su" };
                var subDia = new Subject { SubjectCode = "DIA", SubjectName = "Dia ly" };
                var subSinh = new Subject { SubjectCode = "SINH", SubjectName = "Sinh hoc" };
                var subGDCD = new Subject { SubjectCode = "GDCD", SubjectName = "Giao duc cong dan" };
                var subTin = new Subject { SubjectCode = "TIN", SubjectName = "Tin hoc" };
                await _context.Subjects.AddRangeAsync(
                    subToan, subVat, subHoa, subVan, subAnh, subSu, subDia, subSinh, subGDCD, subTin);
                await _context.SaveChangesAsync();

                // ========== SEMESTERS (full 3-year history) ==========
                // Lop 10 (2022-2023)
                var sem10_1 = new Semester { SemesterName = "Hoc ky 1 (2022-2023) - Lop 10", StartDate = new DateOnly(2022, 9, 5), EndDate = new DateOnly(2023, 1, 15) };
                var sem10_2 = new Semester { SemesterName = "Hoc ky 2 (2022-2023) - Lop 10", StartDate = new DateOnly(2023, 1, 16), EndDate = new DateOnly(2023, 5, 31) };
                // Lop 11 (2023-2024)
                var sem11_1 = new Semester { SemesterName = "Hoc ky 1 (2023-2024) - Lop 11", StartDate = new DateOnly(2023, 9, 4), EndDate = new DateOnly(2024, 1, 14) };
                var sem11_2 = new Semester { SemesterName = "Hoc ky 2 (2023-2024) - Lop 11", StartDate = new DateOnly(2024, 1, 15), EndDate = new DateOnly(2024, 5, 31) };
                // Lop 12 (2024-2025) - hien tai
                var sem1 = new Semester { SemesterName = "Hoc ky 1 (2024-2025) - Lop 12", StartDate = new DateOnly(2024, 9, 2), EndDate = new DateOnly(2025, 1, 17) };
                var sem2 = new Semester { SemesterName = "Hoc ky 2 (2024-2025) - Lop 12", StartDate = new DateOnly(2025, 1, 20), EndDate = new DateOnly(2025, 5, 31) };
                await _context.Semesters.AddRangeAsync(sem10_1, sem10_2, sem11_1, sem11_2, sem1, sem2);
                await _context.SaveChangesAsync();

                // ========== SLOTS (High school periods) ==========
                if (!await _context.Slots.AnyAsync())
                {
                    var slots = new List<Slot>
                    {
                        new Slot { SlotId = 1, StartTime = new TimeOnly(7, 0),  EndTime = new TimeOnly(7, 45) },
                        new Slot { SlotId = 2, StartTime = new TimeOnly(7, 50), EndTime = new TimeOnly(8, 35) },
                        new Slot { SlotId = 3, StartTime = new TimeOnly(8, 40), EndTime = new TimeOnly(9, 25) },
                        new Slot { SlotId = 4, StartTime = new TimeOnly(9, 40), EndTime = new TimeOnly(10, 25) },
                        new Slot { SlotId = 5, StartTime = new TimeOnly(10, 30), EndTime = new TimeOnly(11, 15) },
                    };
                    await _context.Slots.AddRangeAsync(slots);
                    await _context.SaveChangesAsync();
                }

                // ========== CLASSES ==========
                var class12A1 = new Class { ClassName = "12A1", GradeLevel = "12", HomeRoomTeacherId = t1.UserId, SemesterId = sem1.SemesterId };
                var class11B2 = new Class { ClassName = "11B2", GradeLevel = "11", HomeRoomTeacherId = t2.UserId, SemesterId = sem1.SemesterId };
                var class10C3 = new Class { ClassName = "10C3", GradeLevel = "10", HomeRoomTeacherId = t3.UserId, SemesterId = sem1.SemesterId };
                await _context.Classes.AddRangeAsync(class12A1, class11B2, class10C3);
                await _context.SaveChangesAsync();

                // ========== CLASS STUDENTS ==========
                var classStudents = new List<ClassStudent>
                {
                    // 12A1
                    new ClassStudent { ClassId = class12A1.ClassId, UserId = s1.UserId },
                    new ClassStudent { ClassId = class12A1.ClassId, UserId = s2.UserId },
                    new ClassStudent { ClassId = class12A1.ClassId, UserId = s3.UserId },
                    new ClassStudent { ClassId = class12A1.ClassId, UserId = s4.UserId },
                    new ClassStudent { ClassId = class12A1.ClassId, UserId = s5.UserId },
                    // 11B2
                    new ClassStudent { ClassId = class11B2.ClassId, UserId = s6.UserId },
                    new ClassStudent { ClassId = class11B2.ClassId, UserId = s7.UserId },
                    new ClassStudent { ClassId = class11B2.ClassId, UserId = s8.UserId },
                    new ClassStudent { ClassId = class11B2.ClassId, UserId = s9.UserId },
                    // 10C3
                    new ClassStudent { ClassId = class10C3.ClassId, UserId = s10.UserId },
                    new ClassStudent { ClassId = class10C3.ClassId, UserId = s11.UserId },
                    new ClassStudent { ClassId = class10C3.ClassId, UserId = s12.UserId },
                };
                await _context.ClassStudents.AddRangeAsync(classStudents);
                await _context.SaveChangesAsync();

                // ========== SCHEDULES (weekly, relative to today) ==========
                var today = DateOnly.FromDateTime(DateTime.Now);
                var diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
                var monday = today.AddDays(-diff);
                var schedules = new List<Schedule>();

                for (int w = -1; w <= 3; w++)
                {
                    var wk = monday.AddDays(w * 7);
                    // 12A1 timetable (s1 used as representative)
                    schedules.Add(new Schedule { UserId = s1.UserId, TeacherId = t1.UserId, SubjectId = subToan.SubjectId, SlotId = 1, Date = wk.AddDays(0), Room = "12A1", IsOnline = false });
                    schedules.Add(new Schedule { UserId = s1.UserId, TeacherId = t1.UserId, SubjectId = subVan.SubjectId,  SlotId = 2, Date = wk.AddDays(0), Room = "12A1", IsOnline = false });
                    schedules.Add(new Schedule { UserId = s1.UserId, TeacherId = t4.UserId, SubjectId = subAnh.SubjectId,  SlotId = 3, Date = wk.AddDays(1), Room = "12A1", IsOnline = false });
                    schedules.Add(new Schedule { UserId = s1.UserId, TeacherId = t2.UserId, SubjectId = subVat.SubjectId,  SlotId = 1, Date = wk.AddDays(1), Room = "Lab A", IsOnline = false });
                    schedules.Add(new Schedule { UserId = s1.UserId, TeacherId = t2.UserId, SubjectId = subHoa.SubjectId,  SlotId = 2, Date = wk.AddDays(2), Room = "Lab B", IsOnline = false });
                    schedules.Add(new Schedule { UserId = s1.UserId, TeacherId = t5.UserId, SubjectId = subTin.SubjectId,  SlotId = 3, Date = wk.AddDays(2), Room = "Phong May", IsOnline = false });
                    schedules.Add(new Schedule { UserId = s1.UserId, TeacherId = t3.UserId, SubjectId = subSinh.SubjectId, SlotId = 1, Date = wk.AddDays(3), Room = "12A1", IsOnline = false });
                    schedules.Add(new Schedule { UserId = s1.UserId, TeacherId = t1.UserId, SubjectId = subGDCD.SubjectId, SlotId = 2, Date = wk.AddDays(3), Room = "12A1", IsOnline = false });
                    schedules.Add(new Schedule { UserId = s1.UserId, TeacherId = admin.UserId, SubjectId = subSu.SubjectId,   SlotId = 1, Date = wk.AddDays(4), Room = "12A1", IsOnline = false });
                    schedules.Add(new Schedule { UserId = s1.UserId, TeacherId = admin.UserId, SubjectId = subDia.SubjectId,  SlotId = 2, Date = wk.AddDays(4), Room = "12A1", IsOnline = false });

                    // 11B2 (s6)
                    schedules.Add(new Schedule { UserId = s6.UserId, TeacherId = t1.UserId, SubjectId = subToan.SubjectId, SlotId = 1, Date = wk.AddDays(0), Room = "11B2", IsOnline = false });
                    schedules.Add(new Schedule { UserId = s6.UserId, TeacherId = t4.UserId, SubjectId = subAnh.SubjectId,  SlotId = 2, Date = wk.AddDays(0), Room = "11B2", IsOnline = false });
                    schedules.Add(new Schedule { UserId = s6.UserId, TeacherId = t1.UserId, SubjectId = subVan.SubjectId,  SlotId = 1, Date = wk.AddDays(1), Room = "11B2", IsOnline = false });
                    schedules.Add(new Schedule { UserId = s6.UserId, TeacherId = t2.UserId, SubjectId = subVat.SubjectId,  SlotId = 2, Date = wk.AddDays(2), Room = "Lab A", IsOnline = false });
                    schedules.Add(new Schedule { UserId = s6.UserId, TeacherId = t5.UserId, SubjectId = subTin.SubjectId,  SlotId = 1, Date = wk.AddDays(3), Room = "Phong May", IsOnline = false });
                    schedules.Add(new Schedule { UserId = s6.UserId, TeacherId = t3.UserId, SubjectId = subSinh.SubjectId, SlotId = 2, Date = wk.AddDays(4), Room = "11B2", IsOnline = false });
                }
                await _context.Schedules.AddRangeAsync(schedules);
                await _context.SaveChangesAsync();

                // ========== GRADES (3 years of history) ==========
                var grades = new List<Grade>
                {
                    // ===== s1 (Nguyen Van An - 12A1 hien tai) =====
                    // Lop 10 - HK1
                    new Grade { UserId = s1.UserId, SubjectId = subToan.SubjectId, SemesterId = sem10_1.SemesterId, AverageScore = 7.2m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subVan.SubjectId,  SemesterId = sem10_1.SemesterId, AverageScore = 6.8m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subAnh.SubjectId,  SemesterId = sem10_1.SemesterId, AverageScore = 7.5m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subVat.SubjectId,  SemesterId = sem10_1.SemesterId, AverageScore = 6.5m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subHoa.SubjectId,  SemesterId = sem10_1.SemesterId, AverageScore = 6.0m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subSinh.SubjectId, SemesterId = sem10_1.SemesterId, AverageScore = 7.0m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subSu.SubjectId,   SemesterId = sem10_1.SemesterId, AverageScore = 6.2m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subDia.SubjectId,  SemesterId = sem10_1.SemesterId, AverageScore = 6.8m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subTin.SubjectId,  SemesterId = sem10_1.SemesterId, AverageScore = 8.0m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subGDCD.SubjectId, SemesterId = sem10_1.SemesterId, AverageScore = 8.5m, Status = "Passed" },
                    // Lop 10 - HK2
                    new Grade { UserId = s1.UserId, SubjectId = subToan.SubjectId, SemesterId = sem10_2.SemesterId, AverageScore = 7.5m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subVan.SubjectId,  SemesterId = sem10_2.SemesterId, AverageScore = 7.0m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subAnh.SubjectId,  SemesterId = sem10_2.SemesterId, AverageScore = 7.8m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subVat.SubjectId,  SemesterId = sem10_2.SemesterId, AverageScore = 6.8m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subHoa.SubjectId,  SemesterId = sem10_2.SemesterId, AverageScore = 6.5m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subSinh.SubjectId, SemesterId = sem10_2.SemesterId, AverageScore = 7.2m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subTin.SubjectId,  SemesterId = sem10_2.SemesterId, AverageScore = 8.5m, Status = "Passed" },
                    // Lop 11 - HK1
                    new Grade { UserId = s1.UserId, SubjectId = subToan.SubjectId, SemesterId = sem11_1.SemesterId, AverageScore = 8.0m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subVan.SubjectId,  SemesterId = sem11_1.SemesterId, AverageScore = 7.5m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subAnh.SubjectId,  SemesterId = sem11_1.SemesterId, AverageScore = 8.5m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subVat.SubjectId,  SemesterId = sem11_1.SemesterId, AverageScore = 7.2m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subHoa.SubjectId,  SemesterId = sem11_1.SemesterId, AverageScore = 7.8m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subSu.SubjectId,   SemesterId = sem11_1.SemesterId, AverageScore = 6.5m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subDia.SubjectId,  SemesterId = sem11_1.SemesterId, AverageScore = 7.0m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subTin.SubjectId,  SemesterId = sem11_1.SemesterId, AverageScore = 8.8m, Status = "Passed" },
                    // Lop 11 - HK2
                    new Grade { UserId = s1.UserId, SubjectId = subToan.SubjectId, SemesterId = sem11_2.SemesterId, AverageScore = 8.2m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subVan.SubjectId,  SemesterId = sem11_2.SemesterId, AverageScore = 7.8m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subAnh.SubjectId,  SemesterId = sem11_2.SemesterId, AverageScore = 8.8m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subVat.SubjectId,  SemesterId = sem11_2.SemesterId, AverageScore = 7.5m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subHoa.SubjectId,  SemesterId = sem11_2.SemesterId, AverageScore = 8.0m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subTin.SubjectId,  SemesterId = sem11_2.SemesterId, AverageScore = 9.0m, Status = "Passed" },
                    // Lop 12 - HK1 (completed)
                    new Grade { UserId = s1.UserId, SubjectId = subToan.SubjectId, SemesterId = sem1.SemesterId, AverageScore = 8.5m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subVan.SubjectId,  SemesterId = sem1.SemesterId, AverageScore = 7.8m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subAnh.SubjectId,  SemesterId = sem1.SemesterId, AverageScore = 9.0m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subVat.SubjectId,  SemesterId = sem1.SemesterId, AverageScore = 7.5m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subHoa.SubjectId,  SemesterId = sem1.SemesterId, AverageScore = 8.2m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subTin.SubjectId,  SemesterId = sem1.SemesterId, AverageScore = 9.2m, Status = "Passed" },
                    // Lop 12 - HK2 (dang hoc)
                    new Grade { UserId = s1.UserId, SubjectId = subToan.SubjectId, SemesterId = sem2.SemesterId, AverageScore = null, Status = "In Progress" },
                    new Grade { UserId = s1.UserId, SubjectId = subVan.SubjectId,  SemesterId = sem2.SemesterId, AverageScore = null, Status = "In Progress" },
                    new Grade { UserId = s1.UserId, SubjectId = subAnh.SubjectId,  SemesterId = sem2.SemesterId, AverageScore = null, Status = "In Progress" },
                    new Grade { UserId = s1.UserId, SubjectId = subTin.SubjectId,  SemesterId = sem2.SemesterId, AverageScore = null, Status = "In Progress" },

                    // ===== s2 (Tran Thi Binh - 12A1) =====
                    // Lop 10 HK1
                    new Grade { UserId = s2.UserId, SubjectId = subToan.SubjectId, SemesterId = sem10_1.SemesterId, AverageScore = 5.8m, Status = "Passed" },
                    new Grade { UserId = s2.UserId, SubjectId = subVan.SubjectId,  SemesterId = sem10_1.SemesterId, AverageScore = 7.2m, Status = "Passed" },
                    new Grade { UserId = s2.UserId, SubjectId = subAnh.SubjectId,  SemesterId = sem10_1.SemesterId, AverageScore = 6.5m, Status = "Passed" },
                    new Grade { UserId = s2.UserId, SubjectId = subHoa.SubjectId,  SemesterId = sem10_1.SemesterId, AverageScore = 4.8m, Status = "Failed" },
                    new Grade { UserId = s2.UserId, SubjectId = subSinh.SubjectId, SemesterId = sem10_1.SemesterId, AverageScore = 6.5m, Status = "Passed" },
                    // Lop 10 HK2
                    new Grade { UserId = s2.UserId, SubjectId = subToan.SubjectId, SemesterId = sem10_2.SemesterId, AverageScore = 6.0m, Status = "Passed" },
                    new Grade { UserId = s2.UserId, SubjectId = subVan.SubjectId,  SemesterId = sem10_2.SemesterId, AverageScore = 7.5m, Status = "Passed" },
                    new Grade { UserId = s2.UserId, SubjectId = subHoa.SubjectId,  SemesterId = sem10_2.SemesterId, AverageScore = 5.5m, Status = "Passed" },
                    // Lop 11 HK1
                    new Grade { UserId = s2.UserId, SubjectId = subToan.SubjectId, SemesterId = sem11_1.SemesterId, AverageScore = 6.2m, Status = "Passed" },
                    new Grade { UserId = s2.UserId, SubjectId = subVan.SubjectId,  SemesterId = sem11_1.SemesterId, AverageScore = 7.8m, Status = "Passed" },
                    new Grade { UserId = s2.UserId, SubjectId = subSinh.SubjectId, SemesterId = sem11_1.SemesterId, AverageScore = 6.8m, Status = "Passed" },
                    new Grade { UserId = s2.UserId, SubjectId = subHoa.SubjectId,  SemesterId = sem11_1.SemesterId, AverageScore = 4.2m, Status = "Failed" },
                    // Lop 11 HK2
                    new Grade { UserId = s2.UserId, SubjectId = subToan.SubjectId, SemesterId = sem11_2.SemesterId, AverageScore = 6.5m, Status = "Passed" },
                    new Grade { UserId = s2.UserId, SubjectId = subVan.SubjectId,  SemesterId = sem11_2.SemesterId, AverageScore = 8.0m, Status = "Passed" },
                    new Grade { UserId = s2.UserId, SubjectId = subHoa.SubjectId,  SemesterId = sem11_2.SemesterId, AverageScore = 5.5m, Status = "Passed" },
                    // Lop 12 HK1
                    new Grade { UserId = s2.UserId, SubjectId = subToan.SubjectId, SemesterId = sem1.SemesterId, AverageScore = 6.5m, Status = "Passed" },
                    new Grade { UserId = s2.UserId, SubjectId = subVan.SubjectId,  SemesterId = sem1.SemesterId, AverageScore = 8.0m, Status = "Passed" },
                    new Grade { UserId = s2.UserId, SubjectId = subSinh.SubjectId, SemesterId = sem1.SemesterId, AverageScore = 7.2m, Status = "Passed" },
                    new Grade { UserId = s2.UserId, SubjectId = subHoa.SubjectId,  SemesterId = sem1.SemesterId, AverageScore = 4.5m, Status = "Failed" },

                    // ===== s3 (Le Van Cuong - 12A1, hoc gioi) =====
                    // Lop 10
                    new Grade { UserId = s3.UserId, SubjectId = subToan.SubjectId, SemesterId = sem10_1.SemesterId, AverageScore = 9.0m, Status = "Passed" },
                    new Grade { UserId = s3.UserId, SubjectId = subVat.SubjectId,  SemesterId = sem10_1.SemesterId, AverageScore = 8.5m, Status = "Passed" },
                    new Grade { UserId = s3.UserId, SubjectId = subHoa.SubjectId,  SemesterId = sem10_1.SemesterId, AverageScore = 8.8m, Status = "Passed" },
                    new Grade { UserId = s3.UserId, SubjectId = subAnh.SubjectId,  SemesterId = sem10_1.SemesterId, AverageScore = 8.0m, Status = "Passed" },
                    new Grade { UserId = s3.UserId, SubjectId = subToan.SubjectId, SemesterId = sem10_2.SemesterId, AverageScore = 9.2m, Status = "Passed" },
                    new Grade { UserId = s3.UserId, SubjectId = subVat.SubjectId,  SemesterId = sem10_2.SemesterId, AverageScore = 8.8m, Status = "Passed" },
                    new Grade { UserId = s3.UserId, SubjectId = subHoa.SubjectId,  SemesterId = sem10_2.SemesterId, AverageScore = 9.0m, Status = "Passed" },
                    // Lop 11
                    new Grade { UserId = s3.UserId, SubjectId = subToan.SubjectId, SemesterId = sem11_1.SemesterId, AverageScore = 9.3m, Status = "Passed" },
                    new Grade { UserId = s3.UserId, SubjectId = subVat.SubjectId,  SemesterId = sem11_1.SemesterId, AverageScore = 8.8m, Status = "Passed" },
                    new Grade { UserId = s3.UserId, SubjectId = subHoa.SubjectId,  SemesterId = sem11_1.SemesterId, AverageScore = 8.5m, Status = "Passed" },
                    new Grade { UserId = s3.UserId, SubjectId = subAnh.SubjectId,  SemesterId = sem11_1.SemesterId, AverageScore = 8.2m, Status = "Passed" },
                    new Grade { UserId = s3.UserId, SubjectId = subToan.SubjectId, SemesterId = sem11_2.SemesterId, AverageScore = 9.5m, Status = "Passed" },
                    new Grade { UserId = s3.UserId, SubjectId = subVat.SubjectId,  SemesterId = sem11_2.SemesterId, AverageScore = 9.2m, Status = "Passed" },
                    new Grade { UserId = s3.UserId, SubjectId = subHoa.SubjectId,  SemesterId = sem11_2.SemesterId, AverageScore = 9.0m, Status = "Passed" },
                    // Lop 12 HK1
                    new Grade { UserId = s3.UserId, SubjectId = subToan.SubjectId, SemesterId = sem1.SemesterId, AverageScore = 9.5m, Status = "Passed" },
                    new Grade { UserId = s3.UserId, SubjectId = subVat.SubjectId,  SemesterId = sem1.SemesterId, AverageScore = 9.0m, Status = "Passed" },
                    new Grade { UserId = s3.UserId, SubjectId = subHoa.SubjectId,  SemesterId = sem1.SemesterId, AverageScore = 8.8m, Status = "Passed" },
                    new Grade { UserId = s3.UserId, SubjectId = subAnh.SubjectId,  SemesterId = sem1.SemesterId, AverageScore = 8.5m, Status = "Passed" },

                    // ===== s6 (Vu Thi Phuong - 11B2 hien tai) =====
                    // Khi hoc lop 10 (chua co lop rieng, ghi nhan qua userId)
                    new Grade { UserId = s6.UserId, SubjectId = subToan.SubjectId, SemesterId = sem10_1.SemesterId, AverageScore = 6.8m, Status = "Passed" },
                    new Grade { UserId = s6.UserId, SubjectId = subAnh.SubjectId,  SemesterId = sem10_1.SemesterId, AverageScore = 7.5m, Status = "Passed" },
                    new Grade { UserId = s6.UserId, SubjectId = subVan.SubjectId,  SemesterId = sem10_1.SemesterId, AverageScore = 7.2m, Status = "Passed" },
                    new Grade { UserId = s6.UserId, SubjectId = subTin.SubjectId,  SemesterId = sem10_1.SemesterId, AverageScore = 8.8m, Status = "Passed" },
                    new Grade { UserId = s6.UserId, SubjectId = subToan.SubjectId, SemesterId = sem10_2.SemesterId, AverageScore = 7.0m, Status = "Passed" },
                    new Grade { UserId = s6.UserId, SubjectId = subAnh.SubjectId,  SemesterId = sem10_2.SemesterId, AverageScore = 7.8m, Status = "Passed" },
                    new Grade { UserId = s6.UserId, SubjectId = subTin.SubjectId,  SemesterId = sem10_2.SemesterId, AverageScore = 9.0m, Status = "Passed" },
                    // Lop 11 HK1 (hien tai)
                    new Grade { UserId = s6.UserId, SubjectId = subToan.SubjectId, SemesterId = sem1.SemesterId, AverageScore = 7.0m, Status = "Passed" },
                    new Grade { UserId = s6.UserId, SubjectId = subAnh.SubjectId,  SemesterId = sem1.SemesterId, AverageScore = 8.5m, Status = "Passed" },
                    new Grade { UserId = s6.UserId, SubjectId = subVan.SubjectId,  SemesterId = sem1.SemesterId, AverageScore = 7.8m, Status = "Passed" },
                    new Grade { UserId = s6.UserId, SubjectId = subTin.SubjectId,  SemesterId = sem1.SemesterId, AverageScore = 9.2m, Status = "Passed" },

                    // ===== s10 (Tran Van Khanh - 10C3 hien tai) =====
                    // Lop 10 HK1 (dang hoc)
                    new Grade { UserId = s10.UserId, SubjectId = subToan.SubjectId, SemesterId = sem1.SemesterId, AverageScore = 6.8m, Status = "Passed" },
                    new Grade { UserId = s10.UserId, SubjectId = subVan.SubjectId,  SemesterId = sem1.SemesterId, AverageScore = 7.5m, Status = "Passed" },
                    new Grade { UserId = s10.UserId, SubjectId = subAnh.SubjectId,  SemesterId = sem1.SemesterId, AverageScore = 5.8m, Status = "Passed" },
                };
                await _context.Grades.AddRangeAsync(grades);
                await _context.SaveChangesAsync();

                // ========== NEWS ==========
                var news = new List<News>
                {
                    new News { Title = "Lich thi HK2 nam hoc 2024-2025", Content = "Truong thong bao lich thi hoc ky 2 nam hoc 2024-2025 se dien ra tu 20/5 den 31/5/2025. Hoc sinh can on tap day du cac mon hoc.", PublishDate = new DateTime(2025, 3, 1) },
                    new News { Title = "Chuong trinh Tu sach huong nghiep 2025", Content = "Nha truong to chuc chuong trinh tu sach huong nghiep danh cho hoc sinh lop 12 vao thang 4/2025. Dang ky tham gia tai van phong tu van.", PublishDate = new DateTime(2025, 3, 10) },
                    new News { Title = "Hoi thi Van nghe chao mung 30/4 - 1/5", Content = "BGH va Doan truong phat dong hoi thi van nghe chao mung ky niem cac ngay le lon. Cac lop dang ky tiết muc truoc 15/4/2025.", PublishDate = new DateTime(2025, 3, 15) },
                    new News { Title = "Thong bao nghi le Gio To Hung Vuong 2025", Content = "Hoc sinh duoc nghi le Gio To Hung Vuong vao ngay 7/4/2025 (mung 10 thang 3 am lich). Cac em di hoc binh thuong vao thu Hai 8/4/2025.", PublishDate = new DateTime(2025, 3, 18) },
                    new News { Title = "Ket qua khen thuong HK1 nam hoc 2024-2025", Content = "Truong cong bo danh sach hoc sinh gioi, hoc sinh tien tien hoc ky 1. Xin chuc mung cac em dat thanh tich xuat sac!", PublishDate = new DateTime(2025, 2, 5) },
                };
                await _context.News.AddRangeAsync(news);
                await _context.SaveChangesAsync();

                // ========== NOTIFICATIONS ==========
                var notifications = new List<Notification>
                {
                    // Broadcast
                    new Notification { UserId = null, Title = "Nghi le 30/4 - 1/5", Content = "Truong thong bao hoc sinh nghi le tu 28/4 den het 1/5/2025. Di hoc lai tu thu Hai 5/5/2025.", Type = "Info", CreatedAt = new DateTime(2025, 3, 18) },
                    new Notification { UserId = null, Title = "Nop hoc phi HK2", Content = "Hoc sinh vui long nop hoc phi hoc ky 2 truoc ngay 28/3/2025 de tranh phat sinh thu phi tre han.", Type = "Warning", CreatedAt = new DateTime(2025, 3, 10) },
                    // Student specific
                    new Notification { UserId = s1.UserId, Title = "Diem Toan HK1 da cap nhat", Content = "Diem trung binh mon Toan hoc ky 1 cua em da duoc cap nhat: 8.5 - Dat.", Type = "Grade", CreatedAt = new DateTime(2025, 2, 1) },
                    new Notification { UserId = s1.UserId, Title = "Bai tap Tieng Anh den han nop", Content = "Bai tap Writing Unit 5 can nop truoc 20/3/2025. Nop muon se bi tru diem.", Type = "Assignment", CreatedAt = new DateTime(2025, 3, 17) },
                    new Notification { UserId = s2.UserId, Title = "Hoc sinh can gap GVCN", Content = "Em Tran Thi Binh vui long gap co giao chu nhiem vao gio ra choi thu Hai de trao doi ket qua hoc tap.", Type = "Info", CreatedAt = new DateTime(2025, 3, 16) },
                    new Notification { UserId = s6.UserId, Title = "Diem Tin hoc HK1 da cap nhat", Content = "Diem tin hoc hoc ky 1: 9.2 - Xuat sac! Chuc mung em.", Type = "Grade", CreatedAt = new DateTime(2025, 2, 1) },
                };
                await _context.Notifications.AddRangeAsync(notifications);
                await _context.SaveChangesAsync();

                // ========== ASSIGNMENTS ==========
                var today2 = DateOnly.FromDateTime(DateTime.Now);
                var assignments = new List<Assignment>
                {
                    new Assignment { Title = "Bai tap Giai tich - Chuong 3", Description = "Lam cac bai tap trang 85-87 SGK Toan 12. Trinh bay ro rang tung buoc.", SubjectId = subToan.SubjectId, ClassId = class12A1.ClassId, TeacherId = t1.UserId, DueDate = today2.AddDays(3) },
                    new Assignment { Title = "Viet luan 'Cuoc song hien dai'", Description = "Viet bai luan khong qua 600 tu ve chu de: Anh/chi nghi gi ve cuoc song hien dai va nhung thach thuc cua no.", SubjectId = subVan.SubjectId, ClassId = class12A1.ClassId, TeacherId = t1.UserId, DueDate = today2.AddDays(5) },
                    new Assignment { Title = "Writing Unit 5 - Environment", Description = "Write an essay (200-250 words) about environmental problems and solutions. Submit via email.", SubjectId = subAnh.SubjectId, ClassId = class12A1.ClassId, TeacherId = t4.UserId, DueDate = today2.AddDays(2) },
                    new Assignment { Title = "Thi nghiem Hoa hoc bai 12", Description = "Chuan bi bao cao thi nghiem bai 12: Nhan biet cac ion trong dung dich. Mau bao cao nop truoc gio thuc hanh.", SubjectId = subHoa.SubjectId, ClassId = class12A1.ClassId, TeacherId = t2.UserId, DueDate = today2.AddDays(7) },
                    new Assignment { Title = "Bai tap Vat ly - Dong dien xoay chieu", Description = "Giai 15 bai tap chuong dong dien xoay chieu trang 60-63 SGK. Hoan thanh truoc gio kiem tra.", SubjectId = subVat.SubjectId, ClassId = class11B2.ClassId, TeacherId = t2.UserId, DueDate = today2.AddDays(4) },
                    new Assignment { Title = "Bai tap Toan 11 - Xac suat", Description = "Giai bai tap chuong Xac suat thong ke trang 45-50. Neu co thac mac lien he GV qua Zalo lop.", SubjectId = subToan.SubjectId, ClassId = class11B2.ClassId, TeacherId = t1.UserId, DueDate = today2.AddDays(6) },
                    new Assignment { Title = "Bai tap Tin hoc - Phan mem Excel", Description = "Thuc hanh tao bang tinh Excel theo huong dan trang 78-80. Nop file .xlsx vao Zalo lop.", SubjectId = subTin.SubjectId, ClassId = class10C3.ClassId, TeacherId = t5.UserId, DueDate = today2.AddDays(8) },
                };
                await _context.Assignments.AddRangeAsync(assignments);
                await _context.SaveChangesAsync();

                // ========== EXAM SCHEDULES ==========
                var examSchedules = new List<ExamSchedule>
                {
                    // 12A1
                    new ExamSchedule { SubjectId = subToan.SubjectId, ClassId = class12A1.ClassId, SemesterId = sem2.SemesterId, ExamDate = today2.AddDays(14), Room = "Phong 201", SlotId = 1, ExamType = "45-minute" },
                    new ExamSchedule { SubjectId = subVan.SubjectId,  ClassId = class12A1.ClassId, SemesterId = sem2.SemesterId, ExamDate = today2.AddDays(16), Room = "Phong 202", SlotId = 2, ExamType = "45-minute" },
                    new ExamSchedule { SubjectId = subAnh.SubjectId,  ClassId = class12A1.ClassId, SemesterId = sem2.SemesterId, ExamDate = today2.AddDays(21), Room = "Phong 203", SlotId = 1, ExamType = "45-minute" },
                    new ExamSchedule { SubjectId = subVat.SubjectId,  ClassId = class12A1.ClassId, SemesterId = sem2.SemesterId, ExamDate = today2.AddDays(35), Room = "Phong 201", SlotId = 1, ExamType = "Semester" },
                    new ExamSchedule { SubjectId = subHoa.SubjectId,  ClassId = class12A1.ClassId, SemesterId = sem2.SemesterId, ExamDate = today2.AddDays(37), Room = "Phong 202", SlotId = 2, ExamType = "Semester" },
                    new ExamSchedule { SubjectId = subToan.SubjectId, ClassId = class12A1.ClassId, SemesterId = sem2.SemesterId, ExamDate = today2.AddDays(40), Room = "Phong 203", SlotId = 1, ExamType = "Semester" },
                    // 11B2
                    new ExamSchedule { SubjectId = subToan.SubjectId, ClassId = class11B2.ClassId, SemesterId = sem2.SemesterId, ExamDate = today2.AddDays(15), Room = "Phong 301", SlotId = 1, ExamType = "45-minute" },
                    new ExamSchedule { SubjectId = subVat.SubjectId,  ClassId = class11B2.ClassId, SemesterId = sem2.SemesterId, ExamDate = today2.AddDays(18), Room = "Phong 302", SlotId = 2, ExamType = "45-minute" },
                    new ExamSchedule { SubjectId = subToan.SubjectId, ClassId = class11B2.ClassId, SemesterId = sem2.SemesterId, ExamDate = today2.AddDays(42), Room = "Phong 301", SlotId = 1, ExamType = "Semester" },
                };
                await _context.ExamSchedules.AddRangeAsync(examSchedules);
                await _context.SaveChangesAsync();

                // ========== ATTENDANCE (last 30 days for s1 with ~90% attendance) ==========
                var attendances = new List<Attendance>();
                var baseDate = DateOnly.FromDateTime(DateTime.Now);
                // Combine schedules for s1 (10 per week * 5 weeks back)
                var s1Schedules = await _context.Schedules
                    .Where(sc => sc.UserId == s1.UserId && sc.Date <= baseDate)
                    .OrderByDescending(sc => sc.Date)
                    .Take(30)
                    .ToListAsync();

                var statuses = new[] { "Present", "Present", "Present", "Present", "Present",
                                       "Present", "Present", "Present", "Late", "Absent" };
                var rng = new Random(42);
                foreach (var sc in s1Schedules)
                {
                    var status = statuses[rng.Next(statuses.Length)];
                    attendances.Add(new Attendance
                    {
                        ScheduleId = sc.ScheduleId,
                        UserId = s1.UserId,
                        Status = status,
                        Note = status == "Absent" ? "Vang khong phep" : status == "Late" ? "Den tre 5 phut" : null,
                        UpdateTime = DateTime.Now
                    });
                }
                // Also add some for s6 (11B2)
                var s6Schedules = await _context.Schedules
                    .Where(sc => sc.UserId == s6.UserId && sc.Date <= baseDate)
                    .OrderByDescending(sc => sc.Date)
                    .Take(20)
                    .ToListAsync();
                foreach (var sc in s6Schedules)
                {
                    attendances.Add(new Attendance
                    {
                        ScheduleId = sc.ScheduleId,
                        UserId = s6.UserId,
                        Status = statuses[rng.Next(statuses.Length)],
                        UpdateTime = DateTime.Now
                    });
                }
                await _context.Attendances.AddRangeAsync(attendances);
                await _context.SaveChangesAsync();

                // ========== TUITION PAYMENTS ==========
                var tuitions = new List<TuitionPayment>
                {
                    // s1 - 3 nam hoc (6 ky)
                    new TuitionPayment { UserId = s1.UserId, SemesterId = sem10_1.SemesterId, Amount = 3500000, PaidAmount = 3500000, Status = "Paid", PaymentMethod = "BankTransfer", TransactionCode = "TXN2022090501", DueDate = new DateTime(2022, 9, 30), PaidDate = new DateTime(2022, 9, 20) },
                    new TuitionPayment { UserId = s1.UserId, SemesterId = sem10_2.SemesterId, Amount = 3500000, PaidAmount = 3500000, Status = "Paid", PaymentMethod = "BankTransfer", TransactionCode = "TXN2023020201", DueDate = new DateTime(2023, 2, 28), PaidDate = new DateTime(2023, 2, 15) },
                    new TuitionPayment { UserId = s1.UserId, SemesterId = sem11_1.SemesterId, Amount = 3800000, PaidAmount = 3800000, Status = "Paid", PaymentMethod = "MoMo",        TransactionCode = "MOMO20230910",   DueDate = new DateTime(2023, 9, 30), PaidDate = new DateTime(2023, 9, 12) },
                    new TuitionPayment { UserId = s1.UserId, SemesterId = sem11_2.SemesterId, Amount = 3800000, PaidAmount = 3800000, Status = "Paid", PaymentMethod = "MoMo",        TransactionCode = "MOMO20240202",   DueDate = new DateTime(2024, 2, 29), PaidDate = new DateTime(2024, 2, 10) },
                    new TuitionPayment { UserId = s1.UserId, SemesterId = sem1.SemesterId,    Amount = 4000000, PaidAmount = 4000000, Status = "Paid", PaymentMethod = "BankTransfer", TransactionCode = "TXN2024091501", DueDate = new DateTime(2024, 9, 30), PaidDate = new DateTime(2024, 9, 15) },
                    new TuitionPayment { UserId = s1.UserId, SemesterId = sem2.SemesterId,    Amount = 4000000, PaidAmount = 0,       Status = "Unpaid", DueDate = new DateTime(2025, 3, 28), Note = "Vui long nop truoc han de tranh phat sinh phi" },

                    // s2 - HK cuoi chua nop
                    new TuitionPayment { UserId = s2.UserId, SemesterId = sem1.SemesterId, Amount = 4000000, PaidAmount = 4000000, Status = "Paid",    PaymentMethod = "Cash", DueDate = new DateTime(2024, 9, 30), PaidDate = new DateTime(2024, 9, 20) },
                    new TuitionPayment { UserId = s2.UserId, SemesterId = sem2.SemesterId, Amount = 4000000, PaidAmount = 2000000, Status = "Partial", PaymentMethod = "Cash", DueDate = new DateTime(2025, 3, 28), PaidDate = new DateTime(2025, 3, 5), Note = "Da nop mot nua, con lai 2.000.000d" },

                    // s3 - day du
                    new TuitionPayment { UserId = s3.UserId, SemesterId = sem1.SemesterId, Amount = 4000000, PaidAmount = 4000000, Status = "Paid", PaymentMethod = "VNPay", TransactionCode = "VNP2024091503", DueDate = new DateTime(2024, 9, 30), PaidDate = new DateTime(2024, 9, 5) },
                    new TuitionPayment { UserId = s3.UserId, SemesterId = sem2.SemesterId, Amount = 4000000, PaidAmount = 4000000, Status = "Paid", PaymentMethod = "VNPay", TransactionCode = "VNP2025030503", DueDate = new DateTime(2025, 3, 28), PaidDate = new DateTime(2025, 3, 1) },

                    // s6 - 11B2
                    new TuitionPayment { UserId = s6.UserId, SemesterId = sem10_1.SemesterId, Amount = 3500000, PaidAmount = 3500000, Status = "Paid", PaymentMethod = "BankTransfer", DueDate = new DateTime(2022, 9, 30), PaidDate = new DateTime(2022, 9, 25) },
                    new TuitionPayment { UserId = s6.UserId, SemesterId = sem10_2.SemesterId, Amount = 3500000, PaidAmount = 3500000, Status = "Paid", PaymentMethod = "Cash",         DueDate = new DateTime(2023, 2, 28), PaidDate = new DateTime(2023, 2, 20) },
                    new TuitionPayment { UserId = s6.UserId, SemesterId = sem1.SemesterId,    Amount = 3800000, PaidAmount = 0,       Status = "Overdue", DueDate = new DateTime(2024, 9, 30), Note = "Qua han, lien he van phong de duoc ho tro" },

                    // s10 - 10C3
                    new TuitionPayment { UserId = s10.UserId, SemesterId = sem1.SemesterId, Amount = 3500000, PaidAmount = 3500000, Status = "Paid",   PaymentMethod = "MoMo", DueDate = new DateTime(2024, 9, 30), PaidDate = new DateTime(2024, 9, 18) },
                    new TuitionPayment { UserId = s10.UserId, SemesterId = sem2.SemesterId, Amount = 3500000, PaidAmount = 0,       Status = "Unpaid", DueDate = new DateTime(2025, 3, 28) },
                };
                await _context.TuitionPayments.AddRangeAsync(tuitions);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return Ok(new
                {
                    Message = "Seed data thanh cong!",
                    Summary = new
                    {
                        Users = 21,
                        Roles = 4,
                        Subjects = 10,
                        Semesters = 6,
                        Classes = 3,
                        Students = 12,
                        Teachers = 6,
                        Schedules = schedules.Count,
                        Grades = grades.Count,
                        Attendances = attendances.Count,
                        Tuitions = tuitions.Count,
                        News = news.Count,
                        Notifications = notifications.Count,
                        Assignments = assignments.Count,
                        ExamSchedules = examSchedules.Count
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Loi khi seed data: {ex.Message}\n{ex.InnerException?.Message}");
            }
        }

        [HttpDelete("clear-data")]
        public async Task<ActionResult> ClearData()
        {
            try
            {
                _context.ExamSchedules.RemoveRange(_context.ExamSchedules);
                _context.StudentParents.RemoveRange(_context.StudentParents);
                _context.Assignments.RemoveRange(_context.Assignments);
                _context.Notifications.RemoveRange(_context.Notifications);
                _context.TuitionPayments.RemoveRange(_context.TuitionPayments);
                _context.Grades.RemoveRange(_context.Grades);
                _context.Schedules.RemoveRange(_context.Schedules);
                _context.Attendances.RemoveRange(_context.Attendances);
                _context.ClassStudents.RemoveRange(_context.ClassStudents);
                _context.Classes.RemoveRange(_context.Classes);
                _context.News.RemoveRange(_context.News);
                _context.Semesters.RemoveRange(_context.Semesters);
                _context.Subjects.RemoveRange(_context.Subjects);
                _context.UserRoles.RemoveRange(_context.UserRoles);
                _context.Users.RemoveRange(_context.Users);
                _context.Roles.RemoveRange(_context.Roles);
                _context.Slots.RemoveRange(_context.Slots);
                await _context.SaveChangesAsync();

                return Ok("Xoa du lieu thanh cong!");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Loi khi xoa data: {ex.Message}");
            }
        }
    }
}