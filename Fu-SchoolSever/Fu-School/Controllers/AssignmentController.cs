using Fu_School.Models;
using Fu_School.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fu_School.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssignmentController : ControllerBase
    {
        private readonly FuSchoolContext _context;
        public AssignmentController(FuSchoolContext context) => _context = context;

        private static AssignmentDto ToDto(Assignment a) => new AssignmentDto
        {
            AssignmentId = a.AssignmentId, Title = a.Title, Description = a.Description,
            DueDate = a.DueDate, CreatedAt = a.CreatedAt, TeacherName = a.Teacher?.FullName,
            Subject = a.Subject == null ? null : new SubjectDto { SubjectId = a.Subject.SubjectId, SubjectCode = a.Subject.SubjectCode, SubjectName = a.Subject.SubjectName }
        };

        // GET: api/assignment/class/{classId}
        [HttpGet("class/{classId}")]
        public async Task<ActionResult<List<AssignmentDto>>> GetByClass(int classId)
        {
            var list = await _context.Assignments.Where(a => a.ClassId == classId)
                .Include(a => a.Subject).Include(a => a.Teacher)
                .OrderByDescending(a => a.CreatedAt).ToListAsync();
            return Ok(list.Select(ToDto));
        }

        // GET: api/assignment/student/{userId}
        [HttpGet("student/{userId}")]
        public async Task<ActionResult<List<AssignmentDto>>> GetByStudent(int userId)
        {
            var classId = await _context.ClassStudents.Where(cs => cs.UserId == userId).Select(cs => cs.ClassId).FirstOrDefaultAsync();
            if (classId == 0) return Ok(new List<AssignmentDto>());
            var list = await _context.Assignments.Where(a => a.ClassId == classId)
                .Include(a => a.Subject).Include(a => a.Teacher)
                .OrderByDescending(a => a.DueDate).ToListAsync();
            return Ok(list.Select(ToDto));
        }

        // GET: api/assignment/teacher/{teacherId}
        [HttpGet("teacher/{teacherId}")]
        public async Task<ActionResult<List<AssignmentDto>>> GetByTeacher(int teacherId)
        {
            var list = await _context.Assignments.Where(a => a.TeacherId == teacherId)
                .Include(a => a.Subject).Include(a => a.Class).Include(a => a.Teacher)
                .OrderByDescending(a => a.CreatedAt).ToListAsync();
            return Ok(list.Select(ToDto));
        }

        // POST: api/assignment
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAssignmentRequest request)
        {
            var assignment = new Assignment
            {
                Title = request.Title, Description = request.Description,
                SubjectId = request.SubjectId, ClassId = request.ClassId,
                TeacherId = request.TeacherId, DueDate = request.DueDate,
                CreatedAt = DateTime.Now
            };
            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Tao bai tap thanh cong", AssignmentId = assignment.AssignmentId });
        }

        // PUT: api/assignment/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateAssignmentRequest request)
        {
            var a = await _context.Assignments.FindAsync(id);
            if (a == null) return NotFound("Khong tim thay bai tap");
            a.Title = request.Title; a.Description = request.Description;
            a.DueDate = request.DueDate; a.SubjectId = request.SubjectId; a.ClassId = request.ClassId;
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Cap nhat bai tap thanh cong" });
        }

        // DELETE: api/assignment/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var a = await _context.Assignments.FindAsync(id);
            if (a == null) return NotFound("Khong tim thay bai tap");
            _context.Assignments.Remove(a);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Xoa bai tap thanh cong" });
        }
    }

    public class CreateAssignmentRequest
    {
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public int SubjectId { get; set; }
        public int ClassId { get; set; }
        public int TeacherId { get; set; }
        public DateOnly? DueDate { get; set; }
    }
}