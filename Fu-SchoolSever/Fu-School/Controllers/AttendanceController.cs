using Fu_School.Models;
using Fu_School.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fu_School.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceController : ControllerBase
    {
        private readonly FuSchoolContext _context;
        public AttendanceController(FuSchoolContext context) => _context = context;

        // ===== STUDENT =====

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<List<AttendanceDto>>> GetByUser(int userId)
        {
            var records = await _context.Attendances
                .Where(a => a.UserId == userId)
                .Include(a => a.Schedule).ThenInclude(s => s!.Subject)
                .Include(a => a.Schedule).ThenInclude(s => s!.Slot)
                .OrderByDescending(a => a.Schedule!.Date)
                .Select(a => new AttendanceDto
                {
                    AttendanceId = a.AttendanceId, Status = a.Status, Note = a.Note,
                    UpdateTime = a.UpdateTime, Date = a.Schedule!.Date, Room = a.Schedule.Room,
                    Subject = a.Schedule.Subject != null ? new SubjectDto { SubjectId = a.Schedule.Subject.SubjectId, SubjectCode = a.Schedule.Subject.SubjectCode, SubjectName = a.Schedule.Subject.SubjectName } : null,
                    Slot = a.Schedule.Slot != null ? new SlotDto { SlotId = a.Schedule.Slot.SlotId, StartTime = a.Schedule.Slot.StartTime, EndTime = a.Schedule.Slot.EndTime } : null
                }).ToListAsync();
            return Ok(records);
        }

        [HttpGet("user/{userId}/summary")]
        public async Task<ActionResult<AttendanceSummaryDto>> GetSummary(int userId)
        {
            var records = await _context.Attendances.Where(a => a.UserId == userId).ToListAsync();
            var total = records.Count;
            var present = records.Count(a => a.Status == "Present");
            var absent = records.Count(a => a.Status == "Absent");
            var late = records.Count(a => a.Status == "Late");
            var excused = records.Count(a => a.Status == "Excused");
            return Ok(new AttendanceSummaryDto { Total = total, Present = present, Absent = absent, Late = late, Excused = excused, AttendanceRate = total > 0 ? Math.Round((double)(present + late) / total * 100, 1) : 0 });
        }

        // ===== TEACHER =====

        // GET: api/attendance/teacher/{teacherId}/schedules  — buổi dạy gần đây để chọn điểm danh
        [HttpGet("teacher/{teacherId}/schedules")]
        public async Task<IActionResult> GetTeacherSchedules(int teacherId)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            var schedules = await _context.Schedules
                .Include(s => s.Subject).Include(s => s.Slot)
                .Where(s => s.UserId == teacherId && s.Date <= today && s.Date >= today.AddDays(-14))
                .OrderByDescending(s => s.Date).ThenBy(s => s.SlotId)
                .Select(s => new
                {
                    s.ScheduleId, Date = s.Date, Room = s.Room,
                    Subject = s.Subject == null ? null : new { s.Subject.SubjectId, s.Subject.SubjectName, s.Subject.SubjectCode },
                    Slot = s.Slot == null ? null : new { s.Slot.SlotId, s.Slot.StartTime, s.Slot.EndTime },
                    IsMarked = _context.Attendances.Any(a => a.Schedule!.SubjectId == s.SubjectId && a.Schedule.Date == s.Date && a.Schedule.SlotId == s.SlotId)
                }).ToListAsync();
            return Ok(schedules);
        }

        // GET: api/attendance/schedule/{scheduleId}/students  — danh sách HS + trạng thái điểm danh
        [HttpGet("schedule/{scheduleId}/students")]
        public async Task<IActionResult> GetStudentsForSchedule(int scheduleId)
        {
            var schedule = await _context.Schedules.Include(s => s.Subject).Include(s => s.Slot)
                .FirstOrDefaultAsync(s => s.ScheduleId == scheduleId);
            if (schedule == null) return NotFound("Khong tim thay lich hoc");

            var students = await _context.ClassStudents
                .Include(cs => cs.User)
                .Where(cs => _context.Schedules.Any(sc =>
                    sc.Date == schedule.Date && sc.SubjectId == schedule.SubjectId &&
                    sc.SlotId == schedule.SlotId && sc.UserId == cs.UserId))
                .Select(cs => new StudentAttendanceDto
                {
                    UserId = cs.UserId,
                    FullName = cs.User!.FullName ?? "Khong ro ten",
                    AttendanceId = _context.Attendances
                        .Where(a => a.UserId == cs.UserId && a.Schedule!.SubjectId == schedule.SubjectId && a.Schedule.Date == schedule.Date)
                        .Select(a => a.AttendanceId).FirstOrDefault(),
                    Status = _context.Attendances
                        .Where(a => a.UserId == cs.UserId && a.Schedule!.SubjectId == schedule.SubjectId && a.Schedule.Date == schedule.Date)
                        .Select(a => a.Status).FirstOrDefault() ?? "Present",
                    Note = _context.Attendances
                        .Where(a => a.UserId == cs.UserId && a.Schedule!.SubjectId == schedule.SubjectId && a.Schedule.Date == schedule.Date)
                        .Select(a => a.Note).FirstOrDefault()
                }).ToListAsync();

            return Ok(new { Schedule = new { schedule.ScheduleId, schedule.Date, schedule.Room, SubjectName = schedule.Subject?.SubjectName, SlotStart = schedule.Slot?.StartTime, SlotEnd = schedule.Slot?.EndTime }, Students = students });
        }

        // POST: api/attendance/schedule/{scheduleId}/bulk-mark  — điểm danh hàng loạt
        [HttpPost("schedule/{scheduleId}/bulk-mark")]
        public async Task<IActionResult> BulkMark(int scheduleId, [FromBody] List<BulkAttendanceItem> items)
        {
            var schedule = await _context.Schedules.FindAsync(scheduleId);
            if (schedule == null) return NotFound("Khong tim thay lich hoc");

            foreach (var item in items)
            {
                var studentSchedule = await _context.Schedules.FirstOrDefaultAsync(s =>
                    s.UserId == item.UserId && s.Date == schedule.Date &&
                    s.SubjectId == schedule.SubjectId && s.SlotId == schedule.SlotId);
                if (studentSchedule == null) continue;

                var existing = await _context.Attendances
                    .FirstOrDefaultAsync(a => a.UserId == item.UserId && a.ScheduleId == studentSchedule.ScheduleId);
                if (existing != null)
                {
                    existing.Status = item.Status; existing.Note = item.Note; existing.UpdateTime = DateTime.Now;
                }
                else
                {
                    _context.Attendances.Add(new Attendance { ScheduleId = studentSchedule.ScheduleId, UserId = item.UserId, Status = item.Status, Note = item.Note, UpdateTime = DateTime.Now });
                }
            }
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Diem danh thanh cong", Count = items.Count });
        }

        // PUT: api/attendance/{id}/status  — sửa một bản ghi
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] BulkAttendanceItem request)
        {
            var record = await _context.Attendances.FindAsync(id);
            if (record == null) return NotFound();
            record.Status = request.Status; record.Note = request.Note; record.UpdateTime = DateTime.Now;
            await _context.SaveChangesAsync();
            return Ok("Cap nhat thanh cong");
        }
    }

    public class BulkAttendanceItem { public int UserId { get; set; } public string Status { get; set; } = "Present"; public string? Note { get; set; } }
    public class StudentAttendanceDto { public int UserId { get; set; } public string FullName { get; set; } = ""; public int AttendanceId { get; set; } public string Status { get; set; } = "Present"; public string? Note { get; set; } }
}
