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
                    new UserRole { UserId = admin.UserId, RoleId = roleTeacher.RoleId },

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

                // ========== SCHEDULES ==========
                var today = DateOnly.FromDateTime(DateTime.Now);
                var diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
                var monday = today.AddDays(-diff);
                var schedules = new List<Schedule>();

                // t1 teaches Math for 12A1 and 11B2
                // t2 teaches Physics for 12A1 and 11B2
                // t3 teaches Literature for 12A1 and 10C3
                // t4 teaches English for all classes
                // t5 teaches IT for all classes

                for (int w = -1; w <= 2; w++)
                {
                    var wk = monday.AddDays(w * 7);

                    // Monday: t1 - Math - 12A1 (Slot 1, 2)
                    foreach (var s in new[] { s1, s2, s3, s4, s5 }) {
                        schedules.Add(new Schedule { UserId = s.UserId, TeacherId = t1.UserId, SubjectId = subToan.SubjectId, ClassId = class12A1.ClassId, SlotId = 1, Date = wk.AddDays(0), Room = "Room 201" });
                        schedules.Add(new Schedule { UserId = s.UserId, TeacherId = t1.UserId, SubjectId = subToan.SubjectId, ClassId = class12A1.ClassId, SlotId = 2, Date = wk.AddDays(0), Room = "Room 201" });
                    }

                    // Monday: t4 - English - 11B2 (Slot 3, 4)
                    foreach (var s in new[] { s6, s7, s8, s9 }) {
                        schedules.Add(new Schedule { UserId = s.UserId, TeacherId = t4.UserId, SubjectId = subAnh.SubjectId, ClassId = class11B2.ClassId, SlotId = 3, Date = wk.AddDays(0), Room = "Room 302" });
                    }

                    // Tuesday: t2 - Physics - 12A1 (Slot 1, 2)
                    foreach (var s in new[] { s1, s2, s3, s4, s5 }) {
                        schedules.Add(new Schedule { UserId = s.UserId, TeacherId = t2.UserId, SubjectId = subVat.SubjectId, ClassId = class12A1.ClassId, SlotId = 1, Date = wk.AddDays(1), Room = "Lab Physics" });
                    }

                    // Tuesday: t3 - Literature - 10C3 (Slot 1, 2)
                    foreach (var s in new[] { s10, s11, s12 }) {
                        schedules.Add(new Schedule { UserId = s.UserId, TeacherId = t3.UserId, SubjectId = subVan.SubjectId, ClassId = class10C3.ClassId, SlotId = 1, Date = wk.AddDays(1), Room = "Room 101" });
                    }

                    // Wednesday: t5 - IT - 12A1 (Slot 1)
                    foreach (var s in new[] { s1, s2, s3, s4, s5 }) {
                        schedules.Add(new Schedule { UserId = s.UserId, TeacherId = t5.UserId, SubjectId = subTin.SubjectId, ClassId = class12A1.ClassId, SlotId = 1, Date = wk.AddDays(2), Room = "IT Lab" });
                    }

                    // Wednesday: t1 - Math - 11B2 (Slot 2, 3)
                    foreach (var s in new[] { s6, s7, s8, s9 }) {
                        schedules.Add(new Schedule { UserId = s.UserId, TeacherId = t1.UserId, SubjectId = subToan.SubjectId, ClassId = class11B2.ClassId, SlotId = 2, Date = wk.AddDays(2), Room = "Room 302" });
                    }
                }
                await _context.Schedules.AddRangeAsync(schedules);
                await _context.SaveChangesAsync();

                // ========== GRADES ==========
                var grades = new List<Grade>();
                // Add some grades for s1
                grades.Add(new Grade { UserId = s1.UserId, SubjectId = subToan.SubjectId, SemesterId = sem1.SemesterId, AverageScore = 8.5m, Status = "Passed" });
                grades.Add(new Grade { UserId = s1.UserId, SubjectId = subVan.SubjectId,  SemesterId = sem1.SemesterId, AverageScore = 7.0m, Status = "Passed" });
                await _context.Grades.AddRangeAsync(grades);
                await _context.SaveChangesAsync();

                // ========== OTHER DATA ==========
                // Add some assignments
                await _context.Assignments.AddAsync(new Assignment { Title = "Baitap Toan 1", Description = "Lam bai 1-10 trang 5 SGK", SubjectId = subToan.SubjectId, ClassId = class12A1.ClassId, TeacherId = t1.UserId, DueDate = today.AddDays(3) });
                
                // Add some notifications
                await _context.Notifications.AddAsync(new Notification { Title = "Thong bao nghi hoc", Content = "Ngay mai nghi hoc do bao", Type = "Warning", CreatedAt = DateTime.Now });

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