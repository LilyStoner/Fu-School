using Fu_School.Models;
using Fu_School.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fu_School.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExamScheduleController : ControllerBase
    {
        private readonly FuSchoolContext _context;

        public ExamScheduleController(FuSchoolContext context)
        {
            _context = context;
        }

        // GET: api/examschedule/class/{classId}
        [HttpGet("class/{classId}")]
        public async Task<ActionResult<List<ExamScheduleDto>>> GetByClass(int classId)
        {
            var exams = await _context.ExamSchedules
                .Where(e => e.ClassId == classId)
                .Include(e => e.Subject)
                .Include(e => e.Slot)
                .Include(e => e.Class)
                .OrderBy(e => e.ExamDate)
                .Select(e => new ExamScheduleDto
                {
                    ExamScheduleId = e.ExamScheduleId,
                    ExamDate = e.ExamDate,
                    Room = e.Room,
                    ExamType = e.ExamType,
                    ClassName = e.Class != null ? e.Class.ClassName : null,
                    Subject = e.Subject != null ? new SubjectDto
                    {
                        SubjectId = e.Subject.SubjectId,
                        SubjectCode = e.Subject.SubjectCode,
                        SubjectName = e.Subject.SubjectName
                    } : null,
                    Slot = e.Slot != null ? new SlotDto
                    {
                        SlotId = e.Slot.SlotId,
                        StartTime = e.Slot.StartTime,
                        EndTime = e.Slot.EndTime
                    } : null
                })
                .ToListAsync();

            return Ok(exams);
        }

        // GET: api/examschedule/student/{userId}
        [HttpGet("student/{userId}")]
        public async Task<ActionResult<List<ExamScheduleDto>>> GetByStudent(int userId)
        {
            var classIds = await _context.ClassStudents
                .Where(cs => cs.UserId == userId)
                .Select(cs => cs.ClassId)
                .ToListAsync();

            var exams = await _context.ExamSchedules
                .Where(e => e.ClassId != null && classIds.Contains(e.ClassId.Value))
                .Include(e => e.Subject)
                .Include(e => e.Slot)
                .Include(e => e.Class)
                .OrderBy(e => e.ExamDate)
                .Select(e => new ExamScheduleDto
                {
                    ExamScheduleId = e.ExamScheduleId,
                    ExamDate = e.ExamDate,
                    Room = e.Room,
                    ExamType = e.ExamType,
                    ClassName = e.Class != null ? e.Class.ClassName : null,
                    Subject = e.Subject != null ? new SubjectDto
                    {
                        SubjectId = e.Subject.SubjectId,
                        SubjectCode = e.Subject.SubjectCode,
                        SubjectName = e.Subject.SubjectName
                    } : null,
                    Slot = e.Slot != null ? new SlotDto
                    {
                        SlotId = e.Slot.SlotId,
                        StartTime = e.Slot.StartTime,
                        EndTime = e.Slot.EndTime
                    } : null
                })
                .ToListAsync();

            return Ok(exams);
        }

        // GET: api/examschedule/semester/{semesterId}
        [HttpGet("semester/{semesterId}")]
        public async Task<ActionResult<List<ExamScheduleDto>>> GetBySemester(int semesterId)
        {
            var exams = await _context.ExamSchedules
                .Where(e => e.SemesterId == semesterId)
                .Include(e => e.Subject)
                .Include(e => e.Slot)
                .Include(e => e.Class)
                .OrderBy(e => e.ExamDate)
                .Select(e => new ExamScheduleDto
                {
                    ExamScheduleId = e.ExamScheduleId,
                    ExamDate = e.ExamDate,
                    Room = e.Room,
                    ExamType = e.ExamType,
                    ClassName = e.Class != null ? e.Class.ClassName : null,
                    Subject = e.Subject != null ? new SubjectDto
                    {
                        SubjectId = e.Subject.SubjectId,
                        SubjectCode = e.Subject.SubjectCode,
                        SubjectName = e.Subject.SubjectName
                    } : null,
                    Slot = e.Slot != null ? new SlotDto
                    {
                        SlotId = e.Slot.SlotId,
                        StartTime = e.Slot.StartTime,
                        EndTime = e.Slot.EndTime
                    } : null
                })
                .ToListAsync();

            return Ok(exams);
        }
    }
}
