using Fu_School.Models;
using Fu_School.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fu_School.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GradeController : ControllerBase
    {
        private readonly FuSchoolContext _context;
        public GradeController(FuSchoolContext context) => _context = context;

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<GradeDto>>> GetGradesByUser(int userId)
        {
            var grades = await _context.Grades
                .Where(g => g.UserId == userId)
                .Include(g => g.Subject).Include(g => g.Semester)
                .OrderByDescending(g => g.Semester!.StartDate).ThenBy(g => g.Subject!.SubjectName)
                .Select(g => new GradeDto
                {
                    GradeId = g.GradeId, AverageScore = g.AverageScore, Status = g.Status,
                    Subject = g.Subject == null ? null : new SubjectDto { SubjectId = g.Subject.SubjectId, SubjectCode = g.Subject.SubjectCode, SubjectName = g.Subject.SubjectName },
                    Semester = g.Semester == null ? null : new SemesterDto { SemesterId = g.Semester.SemesterId, SemesterName = g.Semester.SemesterName, StartDate = g.Semester.StartDate, EndDate = g.Semester.EndDate }
                }).ToListAsync();
            return Ok(grades);
        }

        [HttpGet("user/{userId}/semester/{semesterId}")]
        public async Task<ActionResult<IEnumerable<GradeDto>>> GetGradesBySemester(int userId, int semesterId)
        {
            var grades = await _context.Grades
                .Where(g => g.UserId == userId && g.SemesterId == semesterId)
                .Include(g => g.Subject).Include(g => g.Semester)
                .OrderBy(g => g.Subject!.SubjectName)
                .Select(g => new GradeDto
                {
                    GradeId = g.GradeId, AverageScore = g.AverageScore, Status = g.Status,
                    Subject = g.Subject == null ? null : new SubjectDto { SubjectId = g.Subject.SubjectId, SubjectCode = g.Subject.SubjectCode, SubjectName = g.Subject.SubjectName },
                    Semester = g.Semester == null ? null : new SemesterDto { SemesterId = g.Semester.SemesterId, SemesterName = g.Semester.SemesterName, StartDate = g.Semester.StartDate, EndDate = g.Semester.EndDate }
                }).ToListAsync();
            return Ok(grades);
        }

        [HttpGet("user/{userId}/summary")]
        public async Task<ActionResult<object>> GetGradeSummary(int userId)
        {
            var grades = await _context.Grades.Where(g => g.UserId == userId && g.AverageScore.HasValue).Include(g => g.Semester).ToListAsync();
            if (!grades.Any()) return Ok(new { OverallGPA = 0.0, TotalCredits = 0, PassedSubjects = 0, FailedSubjects = 0, SemesterSummaries = new List<object>() });
            var overallGPA = grades.Average(g => g.AverageScore ?? 0);
            var passed = grades.Count(g => (g.AverageScore ?? 0) >= 5.0m);
            var failed = grades.Count(g => (g.AverageScore ?? 0) < 5.0m);
            var semesterSummaries = grades.GroupBy(g => new { g.SemesterId, g.Semester!.SemesterName })
                .Select(sg => new { sg.Key.SemesterId, sg.Key.SemesterName, GPA = sg.Average(g => g.AverageScore ?? 0), SubjectCount = sg.Count(), PassedCount = sg.Count(g => (g.AverageScore ?? 0) >= 5.0m), FailedCount = sg.Count(g => (g.AverageScore ?? 0) < 5.0m) })
                .OrderByDescending(s => s.SemesterId).ToList();
            return Ok(new { OverallGPA = Math.Round(overallGPA, 2), TotalSubjects = grades.Count, PassedSubjects = passed, FailedSubjects = failed, SemesterSummaries = semesterSummaries });
        }

        [HttpGet("semesters")]
        public async Task<ActionResult<IEnumerable<SemesterDto>>> GetAllSemesters()
        {
            var semesters = await _context.Semesters.OrderByDescending(s => s.StartDate)
                .Select(s => new SemesterDto { SemesterId = s.SemesterId, SemesterName = s.SemesterName, StartDate = s.StartDate, EndDate = s.EndDate })
                .ToListAsync();
            return Ok(semesters);
        }

        // ===== TEACHER ENDPOINTS =====

        // GET: api/grade/teacher/{teacherId}/classes
        [HttpGet("teacher/{teacherId}/classes")]
        public async Task<IActionResult> GetTeacherClasses(int teacherId)
        {
            var classes = await _context.Schedules
                .Where(s => s.TeacherId == teacherId && s.ClassId != null)
                .Select(s => s.ClassId!.Value)
                .Distinct()
                .Join(
                    _context.Classes,
                    classId => classId,
                    c => c.ClassId,
                    (classId, c) => new { c.ClassId, c.ClassName, c.GradeLevel }
                )
                .OrderBy(c => c.GradeLevel)
                .ThenBy(c => c.ClassName)
                .ToListAsync();

            return Ok(classes);
        }

        // GET: api/grade/teacher/{teacherId}/subjects?classId=1
        [HttpGet("teacher/{teacherId}/subjects")]
        public async Task<IActionResult> GetTeacherSubjects(int teacherId, [FromQuery] int? classId)
        {
            var schedules = _context.Schedules
                .Where(s => s.TeacherId == teacherId && s.SubjectId != null);

            if (classId.HasValue)
                schedules = schedules.Where(s => s.ClassId == classId.Value);

            var subjects = await schedules
                .Select(s => s.SubjectId!.Value)
                .Distinct()
                .Join(
                    _context.Subjects,
                    subjectId => subjectId,
                    sub => sub.SubjectId,
                    (subjectId, sub) => new { sub.SubjectId, sub.SubjectCode, sub.SubjectName }
                )
                .OrderBy(s => s.SubjectName)
                .ToListAsync();

            return Ok(subjects);
        }

        // GET: api/grade/class/{classId}/subject/{subjectId}/semester/{semesterId}
        [HttpGet("class/{classId}/subject/{subjectId}/semester/{semesterId}")]
        public async Task<IActionResult> GetClassGrades(int classId, int subjectId, int semesterId)
        {
            var students = await _context.ClassStudents
                .Include(cs => cs.User)
                .Where(cs => cs.ClassId == classId)
                .Select(cs => new {
                    UserId = cs.UserId,
                    FullName = cs.User!.FullName ?? "Khong ro ten",
                    Grade = _context.Grades
                        .Where(g => g.UserId == cs.UserId && g.SubjectId == subjectId && g.SemesterId == semesterId)
                        .Select(g => new { g.GradeId, g.AverageScore, g.Status }).FirstOrDefault()
                })
                .OrderBy(s => s.FullName).ToListAsync();
            return Ok(students);
        }

        // PUT: api/grade/{gradeId}
        [HttpPut("{gradeId}")]
        public async Task<IActionResult> UpdateGrade(int gradeId, [FromBody] GradeUpdateRequest request)
        {
            var grade = await _context.Grades.FindAsync(gradeId);
            if (grade == null) return NotFound("Khong tim thay diem");
            grade.AverageScore = request.AverageScore;
            grade.Status = request.AverageScore.HasValue ? (request.AverageScore >= 5.0m ? "Passed" : "Failed") : "In Progress";
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Cap nhat diem thanh cong", GradeId = gradeId, AverageScore = grade.AverageScore, Status = grade.Status });
        }

        // POST: api/grade  — create or upsert
        [HttpPost]
        public async Task<IActionResult> CreateGrade([FromBody] GradeCreateRequest request)
        {
            var existing = await _context.Grades.FirstOrDefaultAsync(g =>
                g.UserId == request.UserId && g.SubjectId == request.SubjectId && g.SemesterId == request.SemesterId);
            if (existing != null)
            {
                existing.AverageScore = request.AverageScore;
                existing.Status = request.AverageScore.HasValue ? (request.AverageScore >= 5.0m ? "Passed" : "Failed") : "In Progress";
                await _context.SaveChangesAsync();
                return Ok(new { Message = "Cap nhat diem thanh cong", GradeId = existing.GradeId });
            }
            var grade = new Grade { UserId = request.UserId, SubjectId = request.SubjectId, SemesterId = request.SemesterId, AverageScore = request.AverageScore, Status = request.AverageScore.HasValue ? (request.AverageScore >= 5.0m ? "Passed" : "Failed") : "In Progress" };
            _context.Grades.Add(grade);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Nhap diem thanh cong", GradeId = grade.GradeId });
        }

        // POST: api/grade/bulk-upsert
        [HttpPost("bulk-upsert")]
        public async Task<IActionResult> BulkUpsertGrades([FromBody] GradeBulkUpsertRequest request)
        {
            if (request.Items == null || request.Items.Count == 0)
                return BadRequest("Danh sach diem trong");

            var classStudentIds = await _context.ClassStudents
                .Where(cs => cs.ClassId == request.ClassId)
                .Select(cs => cs.UserId)
                .ToListAsync();

            if (!classStudentIds.Any())
                return BadRequest("Khong tim thay hoc sinh trong lop");

            var validItems = request.Items
                .Where(i => classStudentIds.Contains(i.UserId))
                .ToList();

            if (!validItems.Any())
                return BadRequest("Khong co hoc sinh hop le de cap nhat diem");

            var userIds = validItems.Select(i => i.UserId).Distinct().ToList();
            var existingGrades = await _context.Grades
                .Where(g => userIds.Contains(g.UserId ?? -1)
                            && g.SubjectId == request.SubjectId
                            && g.SemesterId == request.SemesterId)
                .ToListAsync();

            var created = 0;
            var updated = 0;

            foreach (var item in validItems)
            {
                if (item.AverageScore.HasValue && (item.AverageScore < 0 || item.AverageScore > 10))
                    return BadRequest($"Diem khong hop le cho userId={item.UserId}");

                var grade = existingGrades.FirstOrDefault(g => g.UserId == item.UserId);
                if (grade == null)
                {
                    grade = new Grade
                    {
                        UserId = item.UserId,
                        SubjectId = request.SubjectId,
                        SemesterId = request.SemesterId,
                        AverageScore = item.AverageScore,
                        Status = item.AverageScore.HasValue
                            ? (item.AverageScore >= 5.0m ? "Passed" : "Failed")
                            : "In Progress"
                    };
                    _context.Grades.Add(grade);
                    created++;
                }
                else
                {
                    grade.AverageScore = item.AverageScore;
                    grade.Status = item.AverageScore.HasValue
                        ? (item.AverageScore >= 5.0m ? "Passed" : "Failed")
                        : "In Progress";
                    updated++;
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new
            {
                Message = "Luu diem hang loat thanh cong",
                Created = created,
                Updated = updated,
                Total = validItems.Count
            });
        }
    }

    public class GradeUpdateRequest { public decimal? AverageScore { get; set; } }
    public class GradeCreateRequest { public int UserId { get; set; } public int SubjectId { get; set; } public int SemesterId { get; set; } public decimal? AverageScore { get; set; } }
    public class GradeBulkUpsertRequest
    {
        public int ClassId { get; set; }
        public int SubjectId { get; set; }
        public int SemesterId { get; set; }
        public List<GradeBulkItemRequest> Items { get; set; } = new();
    }

    public class GradeBulkItemRequest
    {
        public int UserId { get; set; }
        public decimal? AverageScore { get; set; }
    }
}