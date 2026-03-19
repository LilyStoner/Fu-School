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
    }

    public class GradeUpdateRequest { public decimal? AverageScore { get; set; } }
    public class GradeCreateRequest { public int UserId { get; set; } public int SubjectId { get; set; } public int SemesterId { get; set; } public decimal? AverageScore { get; set; } }
}