using Fu_School.Models;
using Fu_School.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fu_School.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClassController : ControllerBase
    {
        private readonly FuSchoolContext _context;

        public ClassController(FuSchoolContext context)
        {
            _context = context;
        }

        // GET: api/class
        [HttpGet]
        public async Task<ActionResult<List<ClassDto>>> GetAll()
        {
            var classes = await _context.Classes
                .Include(c => c.HomeRoomTeacher)
                .Include(c => c.ClassStudents)
                .Select(c => new ClassDto
                {
                    ClassId = c.ClassId,
                    ClassName = c.ClassName,
                    GradeLevel = c.GradeLevel,
                    HomeRoomTeacherName = c.HomeRoomTeacher != null ? c.HomeRoomTeacher.FullName : null,
                    StudentCount = c.ClassStudents.Count
                })
                .ToListAsync();

            return Ok(classes);
        }

        // GET: api/class/{classId}
        [HttpGet("{classId}")]
        public async Task<ActionResult<ClassDto>> GetById(int classId)
        {
            var c = await _context.Classes
                .Include(c => c.HomeRoomTeacher)
                .Include(c => c.ClassStudents)
                .FirstOrDefaultAsync(c => c.ClassId == classId);

            if (c == null) return NotFound("Lớp học không tồn tại");

            return Ok(new ClassDto
            {
                ClassId = c.ClassId,
                ClassName = c.ClassName,
                GradeLevel = c.GradeLevel,
                HomeRoomTeacherName = c.HomeRoomTeacher?.FullName,
                StudentCount = c.ClassStudents.Count
            });
        }

        // GET: api/class/{classId}/students
        [HttpGet("{classId}/students")]
        public async Task<ActionResult<List<ClassStudentDto>>> GetStudents(int classId)
        {
            var students = await _context.ClassStudents
                .Where(cs => cs.ClassId == classId)
                .Include(cs => cs.User)
                .Select(cs => new ClassStudentDto
                {
                    UserId = cs.UserId,
                    FullName = cs.User.FullName,
                    Phone = cs.User.Phone,
                    Email = cs.User.Email
                })
                .ToListAsync();

            return Ok(students);
        }

        // GET: api/class/student/{userId}  (get class of a student)
        [HttpGet("student/{userId}")]
        public async Task<ActionResult<ClassDto>> GetStudentClass(int userId)
        {
            var cs = await _context.ClassStudents
                .Where(cs => cs.UserId == userId)
                .Include(cs => cs.Class)
                    .ThenInclude(c => c.HomeRoomTeacher)
                .Include(cs => cs.Class)
                    .ThenInclude(c => c.ClassStudents)
                .FirstOrDefaultAsync();

            if (cs == null) return NotFound("Học sinh chưa được phân vào lớp nào");

            return Ok(new ClassDto
            {
                ClassId = cs.Class.ClassId,
                ClassName = cs.Class.ClassName,
                GradeLevel = cs.Class.GradeLevel,
                HomeRoomTeacherName = cs.Class.HomeRoomTeacher?.FullName,
                StudentCount = cs.Class.ClassStudents.Count
            });
        }
    }
}
