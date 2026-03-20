using Fu_School.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fu_School.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SeedController : ControllerBase
    {
        private readonly FuSchoolContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;
        private const string DefaultPassword = "123456";

        public SeedController(FuSchoolContext context, IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        private User CreateUser(string phone, string fullName, string email)
        {
            var user = new User
            {
                Phone = phone,
                FullName = fullName,
                Email = email
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, DefaultPassword);
            return user;
        }

        [HttpPost("reset-all-passwords")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> ResetAllPasswords()
        {
            try
            {
                var users = await _context.Users.ToListAsync();

                if (users.Count == 0)
                    return NotFound("Khong co user de reset mat khau.");

                foreach (var user in users)
                {
                    user.PasswordHash = _passwordHasher.HashPassword(user, DefaultPassword);
                }

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Message = "Da reset toan bo mat khau ve 123456 (dang hash).",
                    UpdatedUsers = users.Count
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Loi reset mat khau: {ex.Message}");
            }
        }

        [HttpPost("seed-data")]
        [Authorize(Roles = "Admin")]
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
                var admin = CreateUser("0900000001", "Nguyen Van Hieu Truong", "hieupho@truong.edu.vn");

                // Teachers
                var t1 = CreateUser("0900000011", "Le Thi Thu Huong", "huong.lt@truong.edu.vn");
                var t2 = CreateUser("0900000012", "Pham Van Duc", "duc.pv@truong.edu.vn");
                var t3 = CreateUser("0900000013", "Tran Thi Mai", "mai.tt@truong.edu.vn");
                var t4 = CreateUser("0900000014", "Nguyen Minh Khoa", "khoa.nm@truong.edu.vn");
                var t5 = CreateUser("0900000015", "Hoang Thi Lan", "lan.ht@truong.edu.vn");
                var t6 = CreateUser("0900000016", "Dang Van Son", "son.dv@truong.edu.vn");
                var t7 = CreateUser("0900000017", "Phan Thi Quynh", "quynh.pt@truong.edu.vn");

                // Students - Class 12A1
                var s1 = CreateUser("0123456789", "Nguyen Van An", "an.nv@hs.edu.vn");
                var s2 = CreateUser("0123456780", "Tran Thi Binh", "binh.tt@hs.edu.vn");
                var s3 = CreateUser("0123456781", "Le Van Cuong", "cuong.lv@hs.edu.vn");
                var s4 = CreateUser("0123456782", "Pham Thi Dung", "dung.pt@hs.edu.vn");
                var s5 = CreateUser("0123456783", "Hoang Van Em", "em.hv@hs.edu.vn");

                // Students - Class 11B2
                var s6 = CreateUser("0123456784", "Vu Thi Phuong", "phuong.vt@hs.edu.vn");
                var s7 = CreateUser("0123456785", "Bui Van Giang", "giang.bv@hs.edu.vn");
                var s8 = CreateUser("0123456786", "Do Thi Hoa", "hoa.dt@hs.edu.vn");
                var s9 = CreateUser("0123456787", "Nguyen Van Hung", "hung.nv@hs.edu.vn");

                // Students - Class 10C3
                var s10 = CreateUser("0123456788", "Tran Van Khanh", "khanh.tv@hs.edu.vn");
                var s11 = CreateUser("0123456790", "Le Thi Lan", "lan.lt@hs.edu.vn");
                var s12 = CreateUser("0123456791", "Pham Van Minh", "minh.pv@hs.edu.vn");

                // Parents
                var p1 = CreateUser("0800000001", "Nguyen Van Ba (phu huynh An)", "ba.nv@gmail.com");
                var p2 = CreateUser("0800000002", "Tran Van Cha (phu huynh Binh)", "cha.tv@gmail.com");
                var p3 = CreateUser("0800000003", "Vu Thi Me (phu huynh Phuong)", "me.vt@gmail.com");

                // Hybrid users (Teacher + Parent)
                var tp1 = CreateUser("0800000101", "Le Thi Minh (Giao vien + Phu huynh)", "minh.lt@truong.edu.vn");
                var tp2 = CreateUser("0800000102", "Do Van Thanh (Giao vien + Phu huynh)", "thanh.dv@truong.edu.vn");

                await _context.Users.AddRangeAsync(
                    admin,
                    t1, t2, t3, t4, t5, t6, t7,
                    s1, s2, s3, s4, s5, s6, s7, s8, s9, s10, s11, s12,
                    p1, p2, p3, tp1, tp2
                );
                await _context.SaveChangesAsync();

                // ========== USER ROLES ==========
                var userRoles = new List<UserRole>
                {
                    new UserRole { UserId = admin.UserId, RoleId = roleAdmin.RoleId },
                    new UserRole { UserId = admin.UserId, RoleId = roleTeacher.RoleId },

                    new UserRole { UserId = t1.UserId, RoleId = roleTeacher.RoleId },
                    new UserRole { UserId = t2.UserId, RoleId = roleTeacher.RoleId },
                    new UserRole { UserId = t3.UserId, RoleId = roleTeacher.RoleId },
                    new UserRole { UserId = t4.UserId, RoleId = roleTeacher.RoleId },
                    new UserRole { UserId = t5.UserId, RoleId = roleTeacher.RoleId },
                    new UserRole { UserId = t6.UserId, RoleId = roleTeacher.RoleId },
                    new UserRole { UserId = t7.UserId, RoleId = roleTeacher.RoleId },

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

                    // Hybrid Teacher + Parent roles
                    new UserRole { UserId = tp1.UserId, RoleId = roleTeacher.RoleId },
                    new UserRole { UserId = tp1.UserId, RoleId = roleParent.RoleId },
                    new UserRole { UserId = tp2.UserId, RoleId = roleTeacher.RoleId },
                    new UserRole { UserId = tp2.UserId, RoleId = roleParent.RoleId },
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
                    new StudentParent { StudentId = s4.UserId, ParentId = p2.UserId },
                    new StudentParent { StudentId = s5.UserId, ParentId = p1.UserId },
                    new StudentParent { StudentId = s7.UserId, ParentId = p3.UserId },
                    new StudentParent { StudentId = s8.UserId, ParentId = p3.UserId },
                    new StudentParent { StudentId = s10.UserId, ParentId = p2.UserId },
                    new StudentParent { StudentId = s11.UserId, ParentId = p1.UserId },
                    new StudentParent { StudentId = s9.UserId, ParentId = tp1.UserId },
                    new StudentParent { StudentId = s12.UserId, ParentId = tp2.UserId },
                };
                await _context.StudentParents.AddRangeAsync(studentParents);
                await _context.SaveChangesAsync();

                // ========== SUBJECTS ==========
                var subToan = new Subject { SubjectCode = "TOAN", SubjectName = "Toán học" };
                var subVat = new Subject { SubjectCode = "VAT", SubjectName = "Vật lý" };
                var subHoa = new Subject { SubjectCode = "HOA", SubjectName = "Hóa học" };
                var subVan = new Subject { SubjectCode = "VAN", SubjectName = "Ngữ văn" };
                var subAnh = new Subject { SubjectCode = "ANH", SubjectName = "Tiếng Anh" };
                var subSu = new Subject { SubjectCode = "SU", SubjectName = "Lịch sử" };
                var subDia = new Subject { SubjectCode = "DIA", SubjectName = "Địa lý" };
                var subSinh = new Subject { SubjectCode = "SINH", SubjectName = "Sinh học" };
                var subGDCD = new Subject { SubjectCode = "GDCD", SubjectName = "GDD Công dân" };
                var subTin = new Subject { SubjectCode = "TIN", SubjectName = "Tin học" };
                await _context.Subjects.AddRangeAsync(
                    subToan, subVat, subHoa, subVan, subAnh, subSu, subDia, subSinh, subGDCD, subTin);
                await _context.SaveChangesAsync();

                // ========== SEMESTERS ==========
                var sem1 = new Semester { SemesterName = "Học kỳ 1 (2024-2025)", StartDate = new DateOnly(2024, 9, 2), EndDate = new DateOnly(2025, 1, 17) };
                var sem2 = new Semester { SemesterName = "Học kỳ 2 (2024-2025)", StartDate = new DateOnly(2025, 1, 20), EndDate = new DateOnly(2025, 5, 31) };
                await _context.Semesters.AddRangeAsync(sem1, sem2);
                await _context.SaveChangesAsync();

                // ========== SLOTS ==========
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
                var class12A1 = new Class { ClassName = "12A1", GradeLevel = "12", HomeRoomTeacherId = t1.UserId, SemesterId = sem2.SemesterId };
                var class11B2 = new Class { ClassName = "11B2", GradeLevel = "11", HomeRoomTeacherId = t2.UserId, SemesterId = sem2.SemesterId };
                var class10C3 = new Class { ClassName = "10C3", GradeLevel = "10", HomeRoomTeacherId = t3.UserId, SemesterId = sem2.SemesterId };
                await _context.Classes.AddRangeAsync(class12A1, class11B2, class10C3);
                await _context.SaveChangesAsync();

                // ========== CLASS STUDENTS ==========
                var classStudents = new List<ClassStudent>();
                foreach (var s in new[] { s1, s2, s3, s4, s5 }) classStudents.Add(new ClassStudent { ClassId = class12A1.ClassId, UserId = s.UserId });
                foreach (var s in new[] { s6, s7, s8, s9 }) classStudents.Add(new ClassStudent { ClassId = class11B2.ClassId, UserId = s.UserId });
                foreach (var s in new[] { s10, s11, s12 }) classStudents.Add(new ClassStudent { ClassId = class10C3.ClassId, UserId = s.UserId });
                await _context.ClassStudents.AddRangeAsync(classStudents);
                await _context.SaveChangesAsync();

                // ========== SCHEDULES (Class-Based) ==========
                var today = DateOnly.FromDateTime(DateTime.Now);
                var diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
                var monday = today.AddDays(-diff);
                var schedules = new List<Schedule>();

                for (int w = -4; w <= 4; w++) // Seed 9 tuan quanh hien tai de test lich hoc theo ngay/tuan
                {
                    var wk = monday.AddDays(w * 7);
                    // 12A1 Schedules
                    schedules.Add(new Schedule { TeacherId = t1.UserId, SubjectId = subToan.SubjectId, ClassId = class12A1.ClassId, SlotId = 1, Date = wk.AddDays(0), Room = "Room 201" });
                    schedules.Add(new Schedule { TeacherId = t1.UserId, SubjectId = subToan.SubjectId, ClassId = class12A1.ClassId, SlotId = 2, Date = wk.AddDays(0), Room = "Room 201" });
                    schedules.Add(new Schedule { TeacherId = t2.UserId, SubjectId = subVat.SubjectId, ClassId = class12A1.ClassId, SlotId = 1, Date = wk.AddDays(1), Room = "Lab Physics" });
                    schedules.Add(new Schedule { TeacherId = t2.UserId, SubjectId = subVat.SubjectId, ClassId = class12A1.ClassId, SlotId = 2, Date = wk.AddDays(1), Room = "Lab Physics" });
                    schedules.Add(new Schedule { TeacherId = t5.UserId, SubjectId = subTin.SubjectId, ClassId = class12A1.ClassId, SlotId = 1, Date = wk.AddDays(2), Room = "IT Lab" });
                    schedules.Add(new Schedule { TeacherId = t5.UserId, SubjectId = subTin.SubjectId, ClassId = class12A1.ClassId, SlotId = 3, Date = wk.AddDays(2), Room = "IT Lab" });
                    schedules.Add(new Schedule { TeacherId = t3.UserId, SubjectId = subVan.SubjectId, ClassId = class12A1.ClassId, SlotId = 1, Date = wk.AddDays(3), Room = "Room 201" });
                    schedules.Add(new Schedule { TeacherId = t3.UserId, SubjectId = subVan.SubjectId, ClassId = class12A1.ClassId, SlotId = 2, Date = wk.AddDays(3), Room = "Room 201" });
                    schedules.Add(new Schedule { TeacherId = t4.UserId, SubjectId = subAnh.SubjectId, ClassId = class12A1.ClassId, SlotId = 2, Date = wk.AddDays(4), Room = "Room 202" });
                    schedules.Add(new Schedule { TeacherId = t4.UserId, SubjectId = subAnh.SubjectId, ClassId = class12A1.ClassId, SlotId = 3, Date = wk.AddDays(4), Room = "Room 202" });
                    schedules.Add(new Schedule { TeacherId = t1.UserId, SubjectId = subToan.SubjectId, ClassId = class12A1.ClassId, SlotId = 4, Date = wk.AddDays(4), Room = "Room 201" });
                    schedules.Add(new Schedule { TeacherId = t4.UserId, SubjectId = subAnh.SubjectId, ClassId = class12A1.ClassId, SlotId = 4, Date = wk.AddDays(5), Room = "Online", IsOnline = true, MeetUrl = "https://meet.google.com/fus-12a1-english" });

                    // 11B2 Schedules
                    schedules.Add(new Schedule { TeacherId = t4.UserId, SubjectId = subAnh.SubjectId, ClassId = class11B2.ClassId, SlotId = 3, Date = wk.AddDays(0), Room = "Room 302" });
                    schedules.Add(new Schedule { TeacherId = t4.UserId, SubjectId = subAnh.SubjectId, ClassId = class11B2.ClassId, SlotId = 4, Date = wk.AddDays(0), Room = "Room 302" });
                    schedules.Add(new Schedule { TeacherId = t3.UserId, SubjectId = subVan.SubjectId, ClassId = class11B2.ClassId, SlotId = 3, Date = wk.AddDays(1), Room = "Room 302" });
                    schedules.Add(new Schedule { TeacherId = t3.UserId, SubjectId = subVan.SubjectId, ClassId = class11B2.ClassId, SlotId = 5, Date = wk.AddDays(1), Room = "Room 302" });
                    schedules.Add(new Schedule { TeacherId = t1.UserId, SubjectId = subToan.SubjectId, ClassId = class11B2.ClassId, SlotId = 2, Date = wk.AddDays(2), Room = "Room 302" });
                    schedules.Add(new Schedule { TeacherId = t1.UserId, SubjectId = subToan.SubjectId, ClassId = class11B2.ClassId, SlotId = 3, Date = wk.AddDays(2), Room = "Room 302" });
                    schedules.Add(new Schedule { TeacherId = t2.UserId, SubjectId = subVat.SubjectId, ClassId = class11B2.ClassId, SlotId = 1, Date = wk.AddDays(3), Room = "Lab Physics" });
                    schedules.Add(new Schedule { TeacherId = t2.UserId, SubjectId = subVat.SubjectId, ClassId = class11B2.ClassId, SlotId = 2, Date = wk.AddDays(3), Room = "Lab Physics" });
                    schedules.Add(new Schedule { TeacherId = t5.UserId, SubjectId = subTin.SubjectId, ClassId = class11B2.ClassId, SlotId = 4, Date = wk.AddDays(4), Room = "IT Lab" });
                    schedules.Add(new Schedule { TeacherId = t5.UserId, SubjectId = subTin.SubjectId, ClassId = class11B2.ClassId, SlotId = 5, Date = wk.AddDays(4), Room = "IT Lab" });
                    schedules.Add(new Schedule { TeacherId = t3.UserId, SubjectId = subVan.SubjectId, ClassId = class11B2.ClassId, SlotId = 5, Date = wk.AddDays(5), Room = "Online", IsOnline = true, MeetUrl = "https://meet.google.com/fus-11b2-van" });

                    // 10C3 Schedules
                    schedules.Add(new Schedule { TeacherId = t1.UserId, SubjectId = subToan.SubjectId, ClassId = class10C3.ClassId, SlotId = 4, Date = wk.AddDays(0), Room = "Room 101" });
                    schedules.Add(new Schedule { TeacherId = t1.UserId, SubjectId = subToan.SubjectId, ClassId = class10C3.ClassId, SlotId = 5, Date = wk.AddDays(0), Room = "Room 101" });
                    schedules.Add(new Schedule { TeacherId = t3.UserId, SubjectId = subVan.SubjectId, ClassId = class10C3.ClassId, SlotId = 1, Date = wk.AddDays(1), Room = "Room 101" });
                    schedules.Add(new Schedule { TeacherId = t4.UserId, SubjectId = subAnh.SubjectId, ClassId = class10C3.ClassId, SlotId = 2, Date = wk.AddDays(1), Room = "Room 101" });
                    schedules.Add(new Schedule { TeacherId = t4.UserId, SubjectId = subAnh.SubjectId, ClassId = class10C3.ClassId, SlotId = 3, Date = wk.AddDays(1), Room = "Room 101" });
                    schedules.Add(new Schedule { TeacherId = t5.UserId, SubjectId = subTin.SubjectId, ClassId = class10C3.ClassId, SlotId = 2, Date = wk.AddDays(3), Room = "IT Lab" });
                    schedules.Add(new Schedule { TeacherId = t5.UserId, SubjectId = subTin.SubjectId, ClassId = class10C3.ClassId, SlotId = 4, Date = wk.AddDays(3), Room = "IT Lab" });
                    schedules.Add(new Schedule { TeacherId = t2.UserId, SubjectId = subVat.SubjectId, ClassId = class10C3.ClassId, SlotId = 3, Date = wk.AddDays(4), Room = "Lab Physics" });
                    schedules.Add(new Schedule { TeacherId = t2.UserId, SubjectId = subVat.SubjectId, ClassId = class10C3.ClassId, SlotId = 4, Date = wk.AddDays(4), Room = "Lab Physics" });
                    schedules.Add(new Schedule { TeacherId = t1.UserId, SubjectId = subToan.SubjectId, ClassId = class10C3.ClassId, SlotId = 5, Date = wk.AddDays(5), Room = "Online", IsOnline = true, MeetUrl = "https://meet.google.com/fus-10c3-math" });
                }
                await _context.Schedules.AddRangeAsync(schedules);
                await _context.SaveChangesAsync();

                // ========== EXAM SCHEDULES ==========
                var examBaseDate = monday.AddDays(14);
                var examSchedules = new List<ExamSchedule>
                {
                    // 12A1
                    new ExamSchedule { ClassId = class12A1.ClassId, SemesterId = sem2.SemesterId, SubjectId = subToan.SubjectId, SlotId = 2, ExamDate = examBaseDate.AddDays(0), Room = "Hall A", ExamType = "45-minute" },
                    new ExamSchedule { ClassId = class12A1.ClassId, SemesterId = sem2.SemesterId, SubjectId = subVan.SubjectId, SlotId = 3, ExamDate = examBaseDate.AddDays(2), Room = "Room 201", ExamType = "45-minute" },
                    new ExamSchedule { ClassId = class12A1.ClassId, SemesterId = sem2.SemesterId, SubjectId = subAnh.SubjectId, SlotId = 4, ExamDate = examBaseDate.AddDays(5), Room = "Room 202", ExamType = "Semester" },
                    new ExamSchedule { ClassId = class12A1.ClassId, SemesterId = sem2.SemesterId, SubjectId = subHoa.SubjectId, SlotId = 5, ExamDate = examBaseDate.AddDays(8), Room = "Lab Chemistry", ExamType = "15-minute" },

                    // 11B2
                    new ExamSchedule { ClassId = class11B2.ClassId, SemesterId = sem2.SemesterId, SubjectId = subToan.SubjectId, SlotId = 1, ExamDate = examBaseDate.AddDays(1), Room = "Hall B", ExamType = "45-minute" },
                    new ExamSchedule { ClassId = class11B2.ClassId, SemesterId = sem2.SemesterId, SubjectId = subVat.SubjectId, SlotId = 3, ExamDate = examBaseDate.AddDays(4), Room = "Lab Physics", ExamType = "15-minute" },
                    new ExamSchedule { ClassId = class11B2.ClassId, SemesterId = sem2.SemesterId, SubjectId = subAnh.SubjectId, SlotId = 5, ExamDate = examBaseDate.AddDays(7), Room = "Room 302", ExamType = "Semester" },
                    new ExamSchedule { ClassId = class11B2.ClassId, SemesterId = sem2.SemesterId, SubjectId = subSu.SubjectId, SlotId = 2, ExamDate = examBaseDate.AddDays(10), Room = "Room 303", ExamType = "45-minute" },

                    // 10C3
                    new ExamSchedule { ClassId = class10C3.ClassId, SemesterId = sem2.SemesterId, SubjectId = subToan.SubjectId, SlotId = 2, ExamDate = examBaseDate.AddDays(3), Room = "Hall C", ExamType = "45-minute" },
                    new ExamSchedule { ClassId = class10C3.ClassId, SemesterId = sem2.SemesterId, SubjectId = subVan.SubjectId, SlotId = 4, ExamDate = examBaseDate.AddDays(6), Room = "Room 101", ExamType = "45-minute" },
                    new ExamSchedule { ClassId = class10C3.ClassId, SemesterId = sem2.SemesterId, SubjectId = subTin.SubjectId, SlotId = 5, ExamDate = examBaseDate.AddDays(9), Room = "IT Lab", ExamType = "Semester" },
                    new ExamSchedule { ClassId = class10C3.ClassId, SemesterId = sem2.SemesterId, SubjectId = subDia.SubjectId, SlotId = 1, ExamDate = examBaseDate.AddDays(11), Room = "Room 102", ExamType = "45-minute" },
                };
                await _context.ExamSchedules.AddRangeAsync(examSchedules);

                // ========== ATTENDANCE (Past week) ==========
                var attendanceRecords = new List<Attendance>();
                var pastSchedules12A1 = schedules
                    .Where(s => s.Date < today && s.ClassId == class12A1.ClassId)
                    .OrderByDescending(s => s.Date)
                    .ThenByDescending(s => s.SlotId)
                    .Take(5)
                    .ToList();
                var pastSchedules11B2 = schedules
                    .Where(s => s.Date < today && s.ClassId == class11B2.ClassId)
                    .OrderByDescending(s => s.Date)
                    .ThenByDescending(s => s.SlotId)
                    .Take(5)
                    .ToList();
                var pastSchedules10C3 = schedules
                    .Where(s => s.Date < today && s.ClassId == class10C3.ClassId)
                    .OrderByDescending(s => s.Date)
                    .ThenByDescending(s => s.SlotId)
                    .Take(5)
                    .ToList();

                for (var i = 0; i < pastSchedules12A1.Count; i++)
                {
                    var sch = pastSchedules12A1[i];
                    attendanceRecords.AddRange(new[]
                    {
                        new Attendance { UserId = s1.UserId, ScheduleId = sch.ScheduleId, Status = "Present", UpdateTime = DateTime.Now.AddDays(-(i + 1)) },
                        new Attendance { UserId = s2.UserId, ScheduleId = sch.ScheduleId, Status = "Present", UpdateTime = DateTime.Now.AddDays(-(i + 1)) },
                        new Attendance { UserId = s3.UserId, ScheduleId = sch.ScheduleId, Status = i == 1 ? "Late" : "Present", Note = i == 1 ? "Den tre 10 phut" : null, UpdateTime = DateTime.Now.AddDays(-(i + 1)) },
                        new Attendance { UserId = s4.UserId, ScheduleId = sch.ScheduleId, Status = "Present", UpdateTime = DateTime.Now.AddDays(-(i + 1)) },
                        new Attendance { UserId = s5.UserId, ScheduleId = sch.ScheduleId, Status = i == 0 ? "Absent" : "Excused", Note = i == 0 ? "Xin phep nghi om" : "Co viec gia dinh", UpdateTime = DateTime.Now.AddDays(-(i + 1)) },
                    });
                }

                for (var i = 0; i < pastSchedules11B2.Count; i++)
                {
                    var sch = pastSchedules11B2[i];
                    attendanceRecords.AddRange(new[]
                    {
                        new Attendance { UserId = s6.UserId, ScheduleId = sch.ScheduleId, Status = "Present", UpdateTime = DateTime.Now.AddDays(-(i + 2)) },
                        new Attendance { UserId = s7.UserId, ScheduleId = sch.ScheduleId, Status = i == 2 ? "Late" : "Present", Note = i == 2 ? "Den tre 5 phut" : null, UpdateTime = DateTime.Now.AddDays(-(i + 2)) },
                        new Attendance { UserId = s8.UserId, ScheduleId = sch.ScheduleId, Status = i == 1 ? "Absent" : "Present", Note = i == 1 ? "Khong ly do" : null, UpdateTime = DateTime.Now.AddDays(-(i + 2)) },
                        new Attendance { UserId = s9.UserId, ScheduleId = sch.ScheduleId, Status = i == 0 ? "Excused" : "Present", Note = i == 0 ? "Di thi the thao" : null, UpdateTime = DateTime.Now.AddDays(-(i + 2)) },
                    });
                }

                for (var i = 0; i < pastSchedules10C3.Count; i++)
                {
                    var sch = pastSchedules10C3[i];
                    attendanceRecords.AddRange(new[]
                    {
                        new Attendance { UserId = s10.UserId, ScheduleId = sch.ScheduleId, Status = "Present", UpdateTime = DateTime.Now.AddDays(-(i + 3)) },
                        new Attendance { UserId = s11.UserId, ScheduleId = sch.ScheduleId, Status = i == 0 ? "Late" : "Present", Note = i == 0 ? "Tac duong" : null, UpdateTime = DateTime.Now.AddDays(-(i + 3)) },
                        new Attendance { UserId = s12.UserId, ScheduleId = sch.ScheduleId, Status = i == 2 ? "Absent" : "Present", Note = i == 2 ? "Nghi benh" : null, UpdateTime = DateTime.Now.AddDays(-(i + 3)) },
                    });
                }

                await _context.Attendances.AddRangeAsync(attendanceRecords);

                // ========== GRADES ==========
                var grades = new List<Grade>
                {
                    // HK1 - lop 12A1
                    new Grade { UserId = s1.UserId, SubjectId = subToan.SubjectId, SemesterId = sem1.SemesterId, AverageScore = 8.5m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subVan.SubjectId, SemesterId = sem1.SemesterId, AverageScore = 7.0m, Status = "Passed" },
                    new Grade { UserId = s2.UserId, SubjectId = subToan.SubjectId, SemesterId = sem1.SemesterId, AverageScore = 7.8m, Status = "Passed" },
                    new Grade { UserId = s2.UserId, SubjectId = subAnh.SubjectId, SemesterId = sem1.SemesterId, AverageScore = 8.2m, Status = "Passed" },
                    new Grade { UserId = s3.UserId, SubjectId = subVat.SubjectId, SemesterId = sem1.SemesterId, AverageScore = 6.4m, Status = "Passed" },
                    new Grade { UserId = s4.UserId, SubjectId = subVan.SubjectId, SemesterId = sem1.SemesterId, AverageScore = 8.1m, Status = "Passed" },
                    new Grade { UserId = s5.UserId, SubjectId = subToan.SubjectId, SemesterId = sem1.SemesterId, AverageScore = 4.9m, Status = "Failed" },

                    // HK1 - lop 11B2
                    new Grade { UserId = s6.UserId, SubjectId = subAnh.SubjectId, SemesterId = sem1.SemesterId, AverageScore = 8.8m, Status = "Passed" },
                    new Grade { UserId = s7.UserId, SubjectId = subToan.SubjectId, SemesterId = sem1.SemesterId, AverageScore = 6.9m, Status = "Passed" },
                    new Grade { UserId = s8.UserId, SubjectId = subVan.SubjectId, SemesterId = sem1.SemesterId, AverageScore = 5.6m, Status = "Passed" },
                    new Grade { UserId = s9.UserId, SubjectId = subVat.SubjectId, SemesterId = sem1.SemesterId, AverageScore = 7.1m, Status = "Passed" },

                    // HK2 - lop 10C3
                    new Grade { UserId = s10.UserId, SubjectId = subToan.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 7.3m, Status = "Passed" },
                    new Grade { UserId = s10.UserId, SubjectId = subTin.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 8.9m, Status = "Passed" },
                    new Grade { UserId = s11.UserId, SubjectId = subVan.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 7.5m, Status = "Passed" },
                    new Grade { UserId = s12.UserId, SubjectId = subAnh.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 6.8m, Status = "Passed" },

                    // HK2 - lop 12A1
                    new Grade { UserId = s1.UserId, SubjectId = subAnh.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 8.7m, Status = "Passed" },
                    new Grade { UserId = s2.UserId, SubjectId = subVan.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 7.9m, Status = "Passed" },
                    new Grade { UserId = s3.UserId, SubjectId = subHoa.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 6.2m, Status = "Passed" },
                    new Grade { UserId = s4.UserId, SubjectId = subToan.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 8.3m, Status = "Passed" },

                    // HK2 - lop 11B2
                    new Grade { UserId = s6.UserId, SubjectId = subSu.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 8.0m, Status = "Passed" },
                    new Grade { UserId = s7.UserId, SubjectId = subVat.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 6.5m, Status = "Passed" },
                    new Grade { UserId = s8.UserId, SubjectId = subAnh.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 5.2m, Status = "Passed" },
                    new Grade { UserId = s9.UserId, SubjectId = subToan.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 4.8m, Status = "Failed" },
                };
                await _context.Grades.AddRangeAsync(grades);

                // ========== TUITION ==========
                foreach (var stu in new[] { s1, s2, s3, s4, s5, s6, s7, s8, s9, s10, s11, s12 })
                {
                    var paidAmount = stu switch
                    {
                        var x when x == s1 || x == s6 => 2500000m,
                        var x when x == s2 || x == s10 => 1000000m,
                        _ => 0m
                    };

                    await _context.TuitionPayments.AddAsync(new TuitionPayment 
                    { 
                        UserId = stu.UserId,
                        SemesterId = sem2.SemesterId,
                        Amount = 2500000,
                        PaidAmount = paidAmount,
                        Status = paidAmount == 2500000m ? "Paid" : paidAmount > 0 ? "Partial" : "Unpaid",
                        PaymentMethod = paidAmount > 0 ? "BankTransfer" : null,
                        TransactionCode = paidAmount > 0 ? $"TXN-{stu.UserId}-{today:yyyyMMdd}" : null,
                        DueDate = today.AddDays(30).ToDateTime(new TimeOnly(23, 59)),
                        PaidDate = paidAmount > 0 ? DateTime.Now.AddDays(-2) : null,
                        Note = paidAmount == 0 ? "Cho thanh toan dot 1" : "Da ghi nhan thanh toan"
                    });

                    var paidAmountSem1 = stu switch
                    {
                        var x when x == s3 || x == s8 => 2000000m,
                        _ => 2500000m
                    };

                    await _context.TuitionPayments.AddAsync(new TuitionPayment
                    {
                        UserId = stu.UserId,
                        SemesterId = sem1.SemesterId,
                        Amount = 2500000,
                        PaidAmount = paidAmountSem1,
                        Status = paidAmountSem1 == 2500000m ? "Paid" : "Partial",
                        PaymentMethod = "Cash",
                        TransactionCode = $"SEM1-{stu.UserId}-{today:yyyyMMdd}",
                        DueDate = sem1.EndDate?.ToDateTime(new TimeOnly(23, 59)),
                        PaidDate = DateTime.Now.AddMonths(-2),
                        Note = paidAmountSem1 == 2500000m ? "Hoan thanh hoc phi HK1" : "Con thieu hoc phi HK1"
                    });

                    await _context.TuitionPayments.AddAsync(new TuitionPayment
                    {
                        UserId = stu.UserId,
                        SemesterId = sem2.SemesterId,
                        Amount = 350000,
                        PaidAmount = stu == s1 || stu == s6 ? 350000 : 0,
                        Status = stu == s1 || stu == s6 ? "Paid" : "Unpaid",
                        PaymentMethod = stu == s1 || stu == s6 ? "VNPay" : null,
                        TransactionCode = stu == s1 || stu == s6 ? $"EXTRA-{stu.UserId}-{today:yyyyMMdd}" : null,
                        DueDate = today.AddDays(45).ToDateTime(new TimeOnly(23, 59)),
                        PaidDate = stu == s1 || stu == s6 ? DateTime.Now.AddDays(-1) : null,
                        Note = "Khoan thu bo sung hoat dong ngoai khoa"
                    });
                }

                // ========== NEWS ==========
                await _context.News.AddRangeAsync(
                    new News { Title = "Khai giang nam hoc moi", Content = "Le khai giang se dien ra vao ngay 5/9 voi nhieu hoat dong dac sac.", PublishDate = DateTime.Now.AddDays(-10) },
                    new News { Title = "Thong bao nghi le 30/4", Content = "Hoc sinh toan truong duoc nghi tu ngay 30/4 den het ngay 3/5.", PublishDate = DateTime.Now.AddDays(-5) },
                    new News { Title = "Ket qua thi hoc sinh gioi", Content = "Truong chung ta co 5 em dat giai nhat trong ky thi HSG cap tinh.", PublishDate = DateTime.Now.AddDays(-2) },
                    new News { Title = "Lich thi giua ky hoc ky 2", Content = "Hoc sinh cac khoi xem lich thi chi tiet tren ung dung va bang tin nha truong.", PublishDate = DateTime.Now.AddDays(-1) },
                    new News { Title = "Cuoc thi sang tao khoa hoc", Content = "Dang ky tham gia cuoc thi sang tao khoa hoc den het thu Sau tuan nay.", PublishDate = DateTime.Now.AddHours(-12) },
                    new News { Title = "Thong bao hoat dong CLB", Content = "Cac CLB hoc thuat mo dang ky thanh vien moi trong thang nay.", PublishDate = DateTime.Now.AddHours(-8) },
                    new News { Title = "Ke hoach on thi cuoi ky", Content = "Nha truong da cap nhat lich on thi cho tung khoi lop.", PublishDate = DateTime.Now.AddHours(-4) },
                    new News { Title = "Tong ket hoc ky", Content = "Le tong ket hoc ky du kien to chuc vao cuoi thang.", PublishDate = DateTime.Now.AddHours(-2) }
                );

                // ========== OTHER DATA ==========
                await _context.Assignments.AddRangeAsync(
                    new Assignment { Title = "Baitap Toan 1", Description = "Lam bai 1-10 trang 5 SGK", SubjectId = subToan.SubjectId, ClassId = class12A1.ClassId, TeacherId = t1.UserId, DueDate = today.AddDays(3) },
                    new Assignment { Title = "Van nghi luan xa hoi", Description = "Viet bai nghi luan 600 chu ve tinh than hoc tap", SubjectId = subVan.SubjectId, ClassId = class12A1.ClassId, TeacherId = t3.UserId, DueDate = today.AddDays(5) },
                    new Assignment { Title = "Bai tap thuc hanh Vat ly", Description = "Hoan thanh bao cao thuc hanh bai con lac lo xo", SubjectId = subVat.SubjectId, ClassId = class11B2.ClassId, TeacherId = t2.UserId, DueDate = today.AddDays(4) },
                    new Assignment { Title = "Project Tin hoc nhom", Description = "Lam slide gioi thieu truong hoc thong minh", SubjectId = subTin.SubjectId, ClassId = class11B2.ClassId, TeacherId = t5.UserId, DueDate = today.AddDays(7) },
                    new Assignment { Title = "Luyen nghe Tieng Anh", Description = "Nghe va tom tat noi dung bai podcast unit 6", SubjectId = subAnh.SubjectId, ClassId = class10C3.ClassId, TeacherId = t4.UserId, DueDate = today.AddDays(2) },
                    new Assignment { Title = "On tap Toan chuong 2", Description = "Lam de cuong on tap chuong ham so bac nhat", SubjectId = subToan.SubjectId, ClassId = class10C3.ClassId, TeacherId = t1.UserId, DueDate = today.AddDays(6) },
                    new Assignment { Title = "On tap mon Su", Description = "Soan de cuong 3 bai Lich su can nho", SubjectId = subSu.SubjectId, ClassId = class11B2.ClassId, TeacherId = t6.UserId, DueDate = today.AddDays(4) },
                    new Assignment { Title = "Bai tap Dia ly", Description = "Lam so do tu duy bai dia ly kinh te", SubjectId = subDia.SubjectId, ClassId = class10C3.ClassId, TeacherId = t7.UserId, DueDate = today.AddDays(5) },
                    new Assignment { Title = "Bai tap Sinh hoc", Description = "Tong hop kien thuc chuong te bao", SubjectId = subSinh.SubjectId, ClassId = class11B2.ClassId, TeacherId = t2.UserId, DueDate = today.AddDays(6) },
                    new Assignment { Title = "Bai tap GDCD", Description = "Viet bai thu hoach ve cong dan so", SubjectId = subGDCD.SubjectId, ClassId = class12A1.ClassId, TeacherId = t3.UserId, DueDate = today.AddDays(7) },
                    new Assignment { Title = "Bai tap Anh van", Description = "Hoan thanh worksheet unit 7", SubjectId = subAnh.SubjectId, ClassId = class11B2.ClassId, TeacherId = t4.UserId, DueDate = today.AddDays(3) }
                );
                await _context.Notifications.AddRangeAsync(
                    new Notification { Title = "Thong bao nghi hoc", Content = "Ngay mai nghi hoc do bao", Type = "Warning", CreatedAt = DateTime.Now, UserId = s1.UserId, IsRead = false },
                    new Notification { Title = "Cap nhat lich thi", Content = "Lich thi hoc ky 2 da duoc cap nhat, vui long kiem tra muc Lich thi.", Type = "Exam", CreatedAt = DateTime.Now.AddMinutes(-30), UserId = null, IsRead = false },
                    new Notification { Title = "Nop hoc phi", Content = "Hoc phi hoc ky 2 can hoan thanh truoc han 30 ngay ke tu hom nay.", Type = "Info", CreatedAt = DateTime.Now.AddHours(-6), UserId = null, IsRead = false },
                    new Notification { Title = "Nhac nho bai tap", Content = "Bai tap Toan 1 can nop truoc han 3 ngay toi.", Type = "Assignment", CreatedAt = DateTime.Now.AddHours(-2), UserId = s2.UserId, IsRead = false },
                    new Notification { Title = "Ket qua diem tong ket", Content = "Diem tong ket hoc ky 1 da co. Vui long vao muc Bang diem de xem chi tiet.", Type = "Grade", CreatedAt = DateTime.Now.AddDays(-1), UserId = s6.UserId, IsRead = true },
                    new Notification { Title = "Thong bao vai tro kep", Content = "Tai khoan giao vien kiem phu huynh da duoc kich hoat.", Type = "Info", CreatedAt = DateTime.Now.AddMinutes(-10), UserId = tp1.UserId, IsRead = false },
                    new Notification { Title = "Thong bao vai tro kep", Content = "Vui long kiem tra danh sach con va lich day trong he thong.", Type = "Info", CreatedAt = DateTime.Now.AddMinutes(-8), UserId = tp2.UserId, IsRead = false },
                    new Notification { Title = "Ke hoach hoc tap tuan moi", Content = "Hoc sinh xem lich hoc va lich on tap duoc cap nhat.", Type = "Info", CreatedAt = DateTime.Now.AddMinutes(-6), UserId = null, IsRead = false },
                    new Notification { Title = "Nhac nho chuyen can", Content = "Ban da vang 1 tiet tuan nay, vui long di hoc day du.", Type = "Warning", CreatedAt = DateTime.Now.AddMinutes(-5), UserId = s5.UserId, IsRead = false },
                    new Notification { Title = "Thong bao hoc phi bo sung", Content = "Khoan thu bo sung ngoai khoa da duoc tao, vui long kiem tra muc hoc phi.", Type = "Info", CreatedAt = DateTime.Now.AddMinutes(-4), UserId = null, IsRead = false },
                    new Notification { Title = "Nhac nop bai Sinh hoc", Content = "Han nop bai tap Sinh hoc con 2 ngay.", Type = "Assignment", CreatedAt = DateTime.Now.AddMinutes(-3), UserId = s8.UserId, IsRead = false }
                );

                // ========== EXTRA SEED BLOCK (Non-user tables only) ==========
                var extraExamSchedules = new List<ExamSchedule>
                {
                    new ExamSchedule { ClassId = class12A1.ClassId, SemesterId = sem1.SemesterId, SubjectId = subToan.SubjectId, SlotId = 1, ExamDate = examBaseDate.AddDays(-20), Room = "Hall A", ExamType = "15-minute" },
                    new ExamSchedule { ClassId = class12A1.ClassId, SemesterId = sem1.SemesterId, SubjectId = subVat.SubjectId, SlotId = 2, ExamDate = examBaseDate.AddDays(-17), Room = "Lab Physics", ExamType = "45-minute" },
                    new ExamSchedule { ClassId = class12A1.ClassId, SemesterId = sem1.SemesterId, SubjectId = subAnh.SubjectId, SlotId = 3, ExamDate = examBaseDate.AddDays(-14), Room = "Room 202", ExamType = "Semester" },
                    new ExamSchedule { ClassId = class11B2.ClassId, SemesterId = sem1.SemesterId, SubjectId = subVan.SubjectId, SlotId = 2, ExamDate = examBaseDate.AddDays(-18), Room = "Room 302", ExamType = "45-minute" },
                    new ExamSchedule { ClassId = class11B2.ClassId, SemesterId = sem1.SemesterId, SubjectId = subSu.SubjectId, SlotId = 4, ExamDate = examBaseDate.AddDays(-15), Room = "Room 303", ExamType = "15-minute" },
                    new ExamSchedule { ClassId = class11B2.ClassId, SemesterId = sem1.SemesterId, SubjectId = subTin.SubjectId, SlotId = 5, ExamDate = examBaseDate.AddDays(-12), Room = "IT Lab", ExamType = "Semester" },
                    new ExamSchedule { ClassId = class10C3.ClassId, SemesterId = sem1.SemesterId, SubjectId = subToan.SubjectId, SlotId = 1, ExamDate = examBaseDate.AddDays(-19), Room = "Hall C", ExamType = "45-minute" },
                    new ExamSchedule { ClassId = class10C3.ClassId, SemesterId = sem1.SemesterId, SubjectId = subDia.SubjectId, SlotId = 3, ExamDate = examBaseDate.AddDays(-16), Room = "Room 102", ExamType = "15-minute" },
                    new ExamSchedule { ClassId = class10C3.ClassId, SemesterId = sem1.SemesterId, SubjectId = subSinh.SubjectId, SlotId = 4, ExamDate = examBaseDate.AddDays(-13), Room = "Lab Biology", ExamType = "Semester" },
                    new ExamSchedule { ClassId = class12A1.ClassId, SemesterId = sem2.SemesterId, SubjectId = subGDCD.SubjectId, SlotId = 2, ExamDate = examBaseDate.AddDays(13), Room = "Room 204", ExamType = "45-minute" },
                    new ExamSchedule { ClassId = class11B2.ClassId, SemesterId = sem2.SemesterId, SubjectId = subHoa.SubjectId, SlotId = 3, ExamDate = examBaseDate.AddDays(14), Room = "Lab Chemistry", ExamType = "45-minute" },
                    new ExamSchedule { ClassId = class10C3.ClassId, SemesterId = sem2.SemesterId, SubjectId = subSu.SubjectId, SlotId = 2, ExamDate = examBaseDate.AddDays(15), Room = "Room 103", ExamType = "45-minute" },
                };
                await _context.ExamSchedules.AddRangeAsync(extraExamSchedules);

                var extraGrades = new List<Grade>
                {
                    new Grade { UserId = s1.UserId, SubjectId = subVat.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 8.1m, Status = "Passed" },
                    new Grade { UserId = s1.UserId, SubjectId = subHoa.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 7.4m, Status = "Passed" },
                    new Grade { UserId = s2.UserId, SubjectId = subVat.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 7.0m, Status = "Passed" },
                    new Grade { UserId = s2.UserId, SubjectId = subTin.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 8.6m, Status = "Passed" },
                    new Grade { UserId = s3.UserId, SubjectId = subAnh.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 6.1m, Status = "Passed" },
                    new Grade { UserId = s3.UserId, SubjectId = subVan.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 6.9m, Status = "Passed" },
                    new Grade { UserId = s4.UserId, SubjectId = subAnh.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 8.4m, Status = "Passed" },
                    new Grade { UserId = s4.UserId, SubjectId = subSinh.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 7.7m, Status = "Passed" },
                    new Grade { UserId = s5.UserId, SubjectId = subVan.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 5.0m, Status = "Passed" },
                    new Grade { UserId = s5.UserId, SubjectId = subAnh.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 4.7m, Status = "Failed" },
                    new Grade { UserId = s6.UserId, SubjectId = subToan.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 8.2m, Status = "Passed" },
                    new Grade { UserId = s6.UserId, SubjectId = subDia.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 7.9m, Status = "Passed" },
                    new Grade { UserId = s7.UserId, SubjectId = subAnh.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 6.3m, Status = "Passed" },
                    new Grade { UserId = s7.UserId, SubjectId = subSu.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 6.7m, Status = "Passed" },
                    new Grade { UserId = s8.UserId, SubjectId = subTin.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 6.0m, Status = "Passed" },
                    new Grade { UserId = s8.UserId, SubjectId = subHoa.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 5.3m, Status = "Passed" },
                    new Grade { UserId = s9.UserId, SubjectId = subVan.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 5.4m, Status = "Passed" },
                    new Grade { UserId = s9.UserId, SubjectId = subDia.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 4.5m, Status = "Failed" },
                    new Grade { UserId = s10.UserId, SubjectId = subAnh.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 7.1m, Status = "Passed" },
                    new Grade { UserId = s10.UserId, SubjectId = subSu.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 6.8m, Status = "Passed" },
                    new Grade { UserId = s11.UserId, SubjectId = subToan.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 7.0m, Status = "Passed" },
                    new Grade { UserId = s11.UserId, SubjectId = subTin.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 8.0m, Status = "Passed" },
                    new Grade { UserId = s12.UserId, SubjectId = subVan.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 6.6m, Status = "Passed" },
                    new Grade { UserId = s12.UserId, SubjectId = subGDCD.SubjectId, SemesterId = sem2.SemesterId, AverageScore = 7.2m, Status = "Passed" },
                };
                await _context.Grades.AddRangeAsync(extraGrades);

                var extraAssignments = new List<Assignment>
                {
                    new Assignment { Title = "De cuong Toan nang cao", Description = "Lam bo de tong hop 20 cau trac nghiem.", SubjectId = subToan.SubjectId, ClassId = class12A1.ClassId, TeacherId = t1.UserId, DueDate = today.AddDays(8) },
                    new Assignment { Title = "Thuc hanh Vat ly 2", Description = "Do gia toc roi tu do va ghi ket qua.", SubjectId = subVat.SubjectId, ClassId = class12A1.ClassId, TeacherId = t2.UserId, DueDate = today.AddDays(9) },
                    new Assignment { Title = "Viet bai van phan tich", Description = "Phan tich nhan vat trong tac pham da hoc.", SubjectId = subVan.SubjectId, ClassId = class11B2.ClassId, TeacherId = t3.UserId, DueDate = today.AddDays(10) },
                    new Assignment { Title = "Luyen tap nghe noi", Description = "Hoan thanh bai nghe unit 8 tren app.", SubjectId = subAnh.SubjectId, ClassId = class11B2.ClassId, TeacherId = t4.UserId, DueDate = today.AddDays(6) },
                    new Assignment { Title = "Bai thuc hanh Python", Description = "Viet chuong trinh quan ly danh ba don gian.", SubjectId = subTin.SubjectId, ClassId = class10C3.ClassId, TeacherId = t5.UserId, DueDate = today.AddDays(11) },
                    new Assignment { Title = "Tong hop Lich su Viet Nam", Description = "Ve timeline cac su kien chinh 1945-1975.", SubjectId = subSu.SubjectId, ClassId = class10C3.ClassId, TeacherId = t6.UserId, DueDate = today.AddDays(12) },
                    new Assignment { Title = "Bao cao Dia ly", Description = "Mo ta dac diem dia hinh khu vuc Trung Bo.", SubjectId = subDia.SubjectId, ClassId = class12A1.ClassId, TeacherId = t7.UserId, DueDate = today.AddDays(7) },
                    new Assignment { Title = "On tap Sinh hoc chuong 3", Description = "Tra loi 15 cau hoi tu luan ngan.", SubjectId = subSinh.SubjectId, ClassId = class11B2.ClassId, TeacherId = t2.UserId, DueDate = today.AddDays(9) },
                    new Assignment { Title = "Case study GDCD", Description = "Phan tich tinh huong phap luat trong doi song.", SubjectId = subGDCD.SubjectId, ClassId = class10C3.ClassId, TeacherId = t3.UserId, DueDate = today.AddDays(13) },
                    new Assignment { Title = "Bai tap Hoa hoc", Description = "Can bang 25 phuong trinh hoa hoc co ban.", SubjectId = subHoa.SubjectId, ClassId = class11B2.ClassId, TeacherId = t2.UserId, DueDate = today.AddDays(8) },
                };
                await _context.Assignments.AddRangeAsync(extraAssignments);

                var extraNews = new List<News>
                {
                    new News { Title = "Hoi thao dinh huong nghe nghiep", Content = "Chuong trinh dinh huong nghe nghiep cho hoc sinh khoi 12.", PublishDate = DateTime.Now.AddDays(-9) },
                    new News { Title = "Lich truc tuan", Content = "Danh sach lop truc nhat va giao vien phu trach da duoc cap nhat.", PublishDate = DateTime.Now.AddDays(-8) },
                    new News { Title = "Thong bao thi thu", Content = "Dot thi thu lan 2 se to chuc vao tuan sau.", PublishDate = DateTime.Now.AddDays(-7) },
                    new News { Title = "Sinh hoat duoi co", Content = "Noi dung sinh hoat duoi co tap trung vao an toan hoc duong.", PublishDate = DateTime.Now.AddDays(-6) },
                    new News { Title = "Phong trao thi dua", Content = "Phat dong phong trao hoc tap va ren luyen thang nay.", PublishDate = DateTime.Now.AddDays(-5) },
                    new News { Title = "Cap nhat lich boi duong", Content = "Lich boi duong hoc sinh gioi da co tren bang tin.", PublishDate = DateTime.Now.AddDays(-4) },
                    new News { Title = "Ngay hoi doc sach", Content = "Thu vien to chuc ngay hoi doc sach vao thu Bay.", PublishDate = DateTime.Now.AddDays(-3) },
                    new News { Title = "Thong bao CLB bong da", Content = "CLB bong da mo dot tuyen thanh vien moi.", PublishDate = DateTime.Now.AddDays(-2) },
                    new News { Title = "Sinh hoat to chuyen mon", Content = "Giao vien cac to hop chuyen mon vao chieu thu Nam.", PublishDate = DateTime.Now.AddDays(-1) },
                    new News { Title = "Nha truong xanh sach dep", Content = "Ke hoach tong ve sinh khuon vien vao cuoi tuan.", PublishDate = DateTime.Now.AddHours(-20) },
                    new News { Title = "Thong bao ky luat", Content = "Nha truong nhac nho ve noi quy dong phuc.", PublishDate = DateTime.Now.AddHours(-16) },
                    new News { Title = "Thong bao thi nghe", Content = "Lich thi nghe ngoai ngu cho hoc sinh khoi 10.", PublishDate = DateTime.Now.AddHours(-12) },
                    new News { Title = "Tang cuong on tap", Content = "Hoc sinh chu dong on tap theo de cuong GV bo mon.", PublishDate = DateTime.Now.AddHours(-8) },
                    new News { Title = "Thong bao mo phong tin hoc", Content = "Phong may mo cua them buoi toi de hoc sinh luyen tap.", PublishDate = DateTime.Now.AddHours(-4) },
                };
                await _context.News.AddRangeAsync(extraNews);

                var extraNotifications = new List<Notification>
                {
                    new Notification { Title = "Nhac hoc sinh 12A1", Content = "On tap de cuong Toan truoc buoi hoc toi.", Type = "Info", CreatedAt = DateTime.Now.AddMinutes(-120), UserId = s1.UserId, IsRead = false },
                    new Notification { Title = "Nhac hoc sinh 12A1", Content = "On tap de cuong Toan truoc buoi hoc toi.", Type = "Info", CreatedAt = DateTime.Now.AddMinutes(-119), UserId = s2.UserId, IsRead = false },
                    new Notification { Title = "Nhac hoc sinh 12A1", Content = "On tap de cuong Toan truoc buoi hoc toi.", Type = "Info", CreatedAt = DateTime.Now.AddMinutes(-118), UserId = s3.UserId, IsRead = false },
                    new Notification { Title = "Nhac hoc sinh 12A1", Content = "On tap de cuong Toan truoc buoi hoc toi.", Type = "Info", CreatedAt = DateTime.Now.AddMinutes(-117), UserId = s4.UserId, IsRead = false },
                    new Notification { Title = "Nhac hoc sinh 12A1", Content = "On tap de cuong Toan truoc buoi hoc toi.", Type = "Info", CreatedAt = DateTime.Now.AddMinutes(-116), UserId = s5.UserId, IsRead = false },
                    new Notification { Title = "Thong bao den phu huynh", Content = "Hop phu huynh cuoi ky du kien to chuc cuoi thang.", Type = "Info", CreatedAt = DateTime.Now.AddMinutes(-110), UserId = p1.UserId, IsRead = false },
                    new Notification { Title = "Thong bao den phu huynh", Content = "Hop phu huynh cuoi ky du kien to chuc cuoi thang.", Type = "Info", CreatedAt = DateTime.Now.AddMinutes(-109), UserId = p2.UserId, IsRead = false },
                    new Notification { Title = "Thong bao den phu huynh", Content = "Hop phu huynh cuoi ky du kien to chuc cuoi thang.", Type = "Info", CreatedAt = DateTime.Now.AddMinutes(-108), UserId = p3.UserId, IsRead = false },
                    new Notification { Title = "Thong bao den phu huynh", Content = "Hop phu huynh cuoi ky du kien to chuc cuoi thang.", Type = "Info", CreatedAt = DateTime.Now.AddMinutes(-107), UserId = tp1.UserId, IsRead = false },
                    new Notification { Title = "Thong bao den phu huynh", Content = "Hop phu huynh cuoi ky du kien to chuc cuoi thang.", Type = "Info", CreatedAt = DateTime.Now.AddMinutes(-106), UserId = tp2.UserId, IsRead = false },
                    new Notification { Title = "Canh bao vang hoc", Content = "Ban co so tiet vang hoc cao hon muc cho phep.", Type = "Warning", CreatedAt = DateTime.Now.AddMinutes(-100), UserId = s8.UserId, IsRead = false },
                    new Notification { Title = "Canh bao vang hoc", Content = "Ban co so tiet vang hoc cao hon muc cho phep.", Type = "Warning", CreatedAt = DateTime.Now.AddMinutes(-99), UserId = s9.UserId, IsRead = false },
                    new Notification { Title = "Nhac nop hoc phi", Content = "Vui long hoan thanh hoc phi bo sung truoc han.", Type = "Info", CreatedAt = DateTime.Now.AddMinutes(-98), UserId = s3.UserId, IsRead = false },
                    new Notification { Title = "Nhac nop hoc phi", Content = "Vui long hoan thanh hoc phi bo sung truoc han.", Type = "Info", CreatedAt = DateTime.Now.AddMinutes(-97), UserId = s4.UserId, IsRead = false },
                    new Notification { Title = "Nhac nop hoc phi", Content = "Vui long hoan thanh hoc phi bo sung truoc han.", Type = "Info", CreatedAt = DateTime.Now.AddMinutes(-96), UserId = s5.UserId, IsRead = false },
                    new Notification { Title = "Lich thi bo sung", Content = "Mot so lich thi bo sung da duoc cap nhat.", Type = "Exam", CreatedAt = DateTime.Now.AddMinutes(-95), UserId = null, IsRead = false },
                    new Notification { Title = "Thong bao CLB", Content = "Mo don dang ky CLB hoc thuat den het tuan.", Type = "Info", CreatedAt = DateTime.Now.AddMinutes(-94), UserId = null, IsRead = false },
                    new Notification { Title = "Nhac nop assignment", Content = "Bai Assignment Anh van sap den han nop.", Type = "Assignment", CreatedAt = DateTime.Now.AddMinutes(-93), UserId = s7.UserId, IsRead = false },
                    new Notification { Title = "Nhac nop assignment", Content = "Bai Assignment Anh van sap den han nop.", Type = "Assignment", CreatedAt = DateTime.Now.AddMinutes(-92), UserId = s10.UserId, IsRead = false },
                    new Notification { Title = "Thong bao cap nhat diem", Content = "Diem moi da duoc cap nhat tren he thong.", Type = "Grade", CreatedAt = DateTime.Now.AddMinutes(-91), UserId = s11.UserId, IsRead = false },
                };
                await _context.Notifications.AddRangeAsync(extraNotifications);

                var extraTuition = new List<TuitionPayment>();
                foreach (var stu in new[] { s1, s2, s3, s4, s5, s6, s7, s8, s9, s10, s11, s12 })
                {
                    var monthlyAmount = 450000m;
                    var paidMonthly = (stu == s1 || stu == s2 || stu == s6 || stu == s10) ? 450000m : 0m;
                    extraTuition.Add(new TuitionPayment
                    {
                        UserId = stu.UserId,
                        SemesterId = sem2.SemesterId,
                        Amount = monthlyAmount,
                        PaidAmount = paidMonthly,
                        Status = paidMonthly == monthlyAmount ? "Paid" : "Unpaid",
                        PaymentMethod = paidMonthly > 0 ? "MoMo" : null,
                        TransactionCode = paidMonthly > 0 ? $"MONTH-{stu.UserId}-{today:yyyyMMdd}" : null,
                        DueDate = today.AddDays(20).ToDateTime(new TimeOnly(23, 59)),
                        PaidDate = paidMonthly > 0 ? DateTime.Now.AddDays(-1) : null,
                        Note = "Khoan thu bo sung thang"
                    });
                }
                await _context.TuitionPayments.AddRangeAsync(extraTuition);

                var extraAttendanceRecords = new List<Attendance>();
                var latestSchedules12A1 = schedules
                    .Where(s => s.Date < today && s.ClassId == class12A1.ClassId)
                    .OrderByDescending(s => s.Date)
                    .ThenByDescending(s => s.SlotId)
                    .Take(2)
                    .ToList();
                var latestSchedules11B2 = schedules
                    .Where(s => s.Date < today && s.ClassId == class11B2.ClassId)
                    .OrderByDescending(s => s.Date)
                    .ThenByDescending(s => s.SlotId)
                    .Take(2)
                    .ToList();
                var latestSchedules10C3 = schedules
                    .Where(s => s.Date < today && s.ClassId == class10C3.ClassId)
                    .OrderByDescending(s => s.Date)
                    .ThenByDescending(s => s.SlotId)
                    .Take(2)
                    .ToList();

                foreach (var sch in latestSchedules12A1)
                {
                    extraAttendanceRecords.AddRange(new[]
                    {
                        new Attendance { UserId = s1.UserId, ScheduleId = sch.ScheduleId, Status = "Present", UpdateTime = DateTime.Now.AddHours(-2) },
                        new Attendance { UserId = s2.UserId, ScheduleId = sch.ScheduleId, Status = "Present", UpdateTime = DateTime.Now.AddHours(-2) },
                        new Attendance { UserId = s3.UserId, ScheduleId = sch.ScheduleId, Status = "Late", Note = "Di chuyen muon", UpdateTime = DateTime.Now.AddHours(-2) },
                        new Attendance { UserId = s4.UserId, ScheduleId = sch.ScheduleId, Status = "Present", UpdateTime = DateTime.Now.AddHours(-2) },
                        new Attendance { UserId = s5.UserId, ScheduleId = sch.ScheduleId, Status = "Excused", Note = "Xin phep truoc", UpdateTime = DateTime.Now.AddHours(-2) },
                    });
                }

                foreach (var sch in latestSchedules11B2)
                {
                    extraAttendanceRecords.AddRange(new[]
                    {
                        new Attendance { UserId = s6.UserId, ScheduleId = sch.ScheduleId, Status = "Present", UpdateTime = DateTime.Now.AddHours(-3) },
                        new Attendance { UserId = s7.UserId, ScheduleId = sch.ScheduleId, Status = "Present", UpdateTime = DateTime.Now.AddHours(-3) },
                        new Attendance { UserId = s8.UserId, ScheduleId = sch.ScheduleId, Status = "Absent", Note = "Nghi khong phep", UpdateTime = DateTime.Now.AddHours(-3) },
                        new Attendance { UserId = s9.UserId, ScheduleId = sch.ScheduleId, Status = "Present", UpdateTime = DateTime.Now.AddHours(-3) },
                    });
                }

                foreach (var sch in latestSchedules10C3)
                {
                    extraAttendanceRecords.AddRange(new[]
                    {
                        new Attendance { UserId = s10.UserId, ScheduleId = sch.ScheduleId, Status = "Present", UpdateTime = DateTime.Now.AddHours(-4) },
                        new Attendance { UserId = s11.UserId, ScheduleId = sch.ScheduleId, Status = "Present", UpdateTime = DateTime.Now.AddHours(-4) },
                        new Attendance { UserId = s12.UserId, ScheduleId = sch.ScheduleId, Status = "Late", Note = "Den sau gio vao lop", UpdateTime = DateTime.Now.AddHours(-4) },
                    });
                }
                await _context.Attendances.AddRangeAsync(extraAttendanceRecords);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok("Seed data thanh cong!");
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