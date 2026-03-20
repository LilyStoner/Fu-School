using Fu_School.Models;
using Fu_School.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fu_School.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScheduleController : ControllerBase
    {
        private readonly FuSchoolContext _context;

        public ScheduleController(FuSchoolContext context)
        {
            _context = context;
        }

        private async Task<int?> GetUserClassId(int userId)
        {
            var classStudent = await _context.ClassStudents
                .FirstOrDefaultAsync(cs => cs.UserId == userId);
            return classStudent?.ClassId;
        }

        [HttpGet("user/{userId}/today")]
        public async Task<ActionResult<IEnumerable<ScheduleDto>>> GetTodaySchedule(int userId)
        {
            try
            {
                var classId = await GetUserClassId(userId);
                if (classId == null) return Ok(new List<ScheduleDto>());

                var today = DateOnly.FromDateTime(DateTime.Now);
                var schedules = await _context.Schedules
                    .Where(s => s.ClassId == classId && s.Date == today)
                    .Include(s => s.Subject)
                    .Include(s => s.Slot)
                    .Include(s => s.Class)
                    .OrderBy(s => s.Slot!.StartTime)
                    .Select(s => new ScheduleDto
                    {
                        ScheduleId = s.ScheduleId,
                        Date = s.Date,
                        Room = s.Room,
                        IsOnline = s.IsOnline,
                        MeetUrl = s.MeetUrl,
                        Subject = s.Subject == null ? null : new SubjectDto
                        {
                            SubjectId = s.Subject.SubjectId,
                            SubjectCode = s.Subject.SubjectCode,
                            SubjectName = s.Subject.SubjectName
                        },
                        Slot = s.Slot == null ? null : new SlotDto
                        {
                            SlotId = s.Slot.SlotId,
                            StartTime = s.Slot.StartTime,
                            EndTime = s.Slot.EndTime
                        },
                        ClassId = s.ClassId,
                        ClassName = s.Class != null ? s.Class.ClassName : null
                    })
                    .ToListAsync();

                return Ok(schedules);
            }
            catch (Exception)
            {
                return StatusCode(500, "Có lỗi xảy ra khi lấy lịch học hôm nay");
            }
        }

        [HttpGet("user/{userId}/week")]
        public async Task<ActionResult<IEnumerable<ScheduleDto>>> GetWeekSchedule(int userId)
        {
            try
            {
                var classId = await GetUserClassId(userId);
                if (classId == null) return Ok(new List<ScheduleDto>());

                var today = DateOnly.FromDateTime(DateTime.Now);
                var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
                var endOfWeek = startOfWeek.AddDays(6);

                var schedules = await _context.Schedules
                    .Where(s => s.ClassId == classId && s.Date >= startOfWeek && s.Date <= endOfWeek)
                    .Include(s => s.Subject)
                    .Include(s => s.Slot)
                    .Include(s => s.Class)
                    .OrderBy(s => s.Date)
                    .ThenBy(s => s.Slot!.StartTime)
                    .Select(s => new ScheduleDto
                    {
                        ScheduleId = s.ScheduleId,
                        Date = s.Date,
                        Room = s.Room,
                        IsOnline = s.IsOnline,
                        MeetUrl = s.MeetUrl,
                        Subject = s.Subject == null ? null : new SubjectDto
                        {
                            SubjectId = s.Subject.SubjectId,
                            SubjectCode = s.Subject.SubjectCode,
                            SubjectName = s.Subject.SubjectName
                        },
                        Slot = s.Slot == null ? null : new SlotDto
                        {
                            SlotId = s.Slot.SlotId,
                            StartTime = s.Slot.StartTime,
                            EndTime = s.Slot.EndTime
                        },
                        ClassId = s.ClassId,
                        ClassName = s.Class != null ? s.Class.ClassName : null
                    })
                    .ToListAsync();

                return Ok(schedules);
            }
            catch (Exception)
            {
                return StatusCode(500, "Có lỗi xảy ra khi lấy lịch học tuần này");
            }
        }

        [HttpGet("user/{userId}/date/{date}")]
        public async Task<ActionResult<IEnumerable<ScheduleDto>>> GetScheduleByDate(int userId, string date)
        {
            try
            {
                if (!DateOnly.TryParse(date, out var parsedDate))
                {
                    return BadRequest("Định dạng ngày không hợp lệ. Sử dụng định dạng: YYYY-MM-DD");
                }

                var classId = await GetUserClassId(userId);
                if (classId == null) return Ok(new List<ScheduleDto>());

                var schedules = await _context.Schedules
                    .Where(s => s.ClassId == classId && s.Date == parsedDate)
                    .Include(s => s.Subject)
                    .Include(s => s.Slot)
                    .Include(s => s.Class)
                    .OrderBy(s => s.Slot!.StartTime)
                    .Select(s => new ScheduleDto
                    {
                        ScheduleId = s.ScheduleId,
                        Date = s.Date,
                        Room = s.Room,
                        IsOnline = s.IsOnline,
                        MeetUrl = s.MeetUrl,
                        Subject = s.Subject == null ? null : new SubjectDto
                        {
                            SubjectId = s.Subject.SubjectId,
                            SubjectCode = s.Subject.SubjectCode,
                            SubjectName = s.Subject.SubjectName
                        },
                        Slot = s.Slot == null ? null : new SlotDto
                        {
                            SlotId = s.Slot.SlotId,
                            StartTime = s.Slot.StartTime,
                            EndTime = s.Slot.EndTime
                        },
                        ClassId = s.ClassId,
                        ClassName = s.Class != null ? s.Class.ClassName : null
                    })
                    .ToListAsync();

                return Ok(schedules);
            }
            catch (Exception)
            {
                return StatusCode(500, "Có lỗi xảy ra khi lấy lịch học theo ngày");
            }
        }

        [HttpGet("teacher/{teacherId}/week")]
        public async Task<ActionResult<IEnumerable<ScheduleDto>>> GetTeacherWeekSchedule(int teacherId)
        {
            try
            {
                var today2 = DateOnly.FromDateTime(DateTime.Now);
                var diff = (today2.DayOfWeek == DayOfWeek.Sunday) ? 6 : (int)today2.DayOfWeek - 1;
                var startOfWeek = today2.AddDays(-diff);
                var endOfWeek = startOfWeek.AddDays(6);

                var schedules = await _context.Schedules
                    .Where(s => s.TeacherId == teacherId && s.Date >= startOfWeek && s.Date <= endOfWeek)
                    .Include(s => s.Subject)
                    .Include(s => s.Slot)
                    .Include(s => s.Class)
                    .OrderBy(s => s.Date)
                    .ThenBy(s => s.Slot!.StartTime)
                    .Select(s => new ScheduleDto
                    {
                        ScheduleId = s.ScheduleId,
                        Date = s.Date,
                        Room = s.Room,
                        IsOnline = s.IsOnline,
                        MeetUrl = s.MeetUrl,
                        Subject = s.Subject == null ? null : new SubjectDto
                        {
                            SubjectId = s.Subject.SubjectId,
                            SubjectCode = s.Subject.SubjectCode,
                            SubjectName = s.Subject.SubjectName
                        },
                        Slot = s.Slot == null ? null : new SlotDto
                        {
                            SlotId = s.Slot.SlotId,
                            StartTime = s.Slot.StartTime,
                            EndTime = s.Slot.EndTime
                        },
                        ClassId = s.ClassId,
                        ClassName = s.Class != null ? s.Class.ClassName : null
                    })
                    .ToListAsync();

                return Ok(schedules);
            }
            catch (Exception)
            {
                return StatusCode(500, "Có lỗi xảy ra khi lấy lịch giảng dạy tuần này");
            }
        }

        [HttpGet("teacher/{teacherId}/today")]
        public async Task<ActionResult<IEnumerable<ScheduleDto>>> GetTeacherTodaySchedule(int teacherId)
        {
            try
            {
                var today = DateOnly.FromDateTime(DateTime.Now);
                var schedules = await _context.Schedules
                    .Where(s => s.TeacherId == teacherId && s.Date == today)
                    .Include(s => s.Subject)
                    .Include(s => s.Slot)
                    .Include(s => s.Class)
                    .OrderBy(s => s.Slot!.StartTime)
                    .Select(s => new ScheduleDto
                    {
                        ScheduleId = s.ScheduleId,
                        Date = s.Date,
                        Room = s.Room,
                        IsOnline = s.IsOnline,
                        MeetUrl = s.MeetUrl,
                        Subject = s.Subject == null ? null : new SubjectDto
                        {
                            SubjectId = s.Subject.SubjectId,
                            SubjectCode = s.Subject.SubjectCode,
                            SubjectName = s.Subject.SubjectName
                        },
                        Slot = s.Slot == null ? null : new SlotDto
                        {
                            SlotId = s.Slot.SlotId,
                            StartTime = s.Slot.StartTime,
                            EndTime = s.Slot.EndTime
                        },
                        ClassId = s.ClassId,
                        ClassName = s.Class != null ? s.Class.ClassName : null
                    })
                    .ToListAsync();

                return Ok(schedules);
            }
            catch (Exception)
            {
                return StatusCode(500, "Có lỗi xảy ra khi lấy lịch giảng dạy hôm nay");
            }
        }

        [HttpGet("teacher/{teacherId}/date/{date}")]
        public async Task<ActionResult<IEnumerable<ScheduleDto>>> GetTeacherScheduleByDate(int teacherId, string date)
        {
            try
            {
                if (!DateOnly.TryParse(date, out var parsedDate))
                {
                    return BadRequest("Định dạng ngày không hợp lệ. Sử dụng định dạng: YYYY-MM-DD");
                }

                var schedules = await _context.Schedules
                    .Where(s => s.TeacherId == teacherId && s.Date == parsedDate)
                    .Include(s => s.Subject)
                    .Include(s => s.Slot)
                    .Include(s => s.Class)
                    .OrderBy(s => s.Slot!.StartTime)
                    .Select(s => new ScheduleDto
                    {
                        ScheduleId = s.ScheduleId,
                        Date = s.Date,
                        Room = s.Room,
                        IsOnline = s.IsOnline,
                        MeetUrl = s.MeetUrl,
                        Subject = s.Subject == null ? null : new SubjectDto
                        {
                            SubjectId = s.Subject.SubjectId,
                            SubjectCode = s.Subject.SubjectCode,
                            SubjectName = s.Subject.SubjectName
                        },
                        Slot = s.Slot == null ? null : new SlotDto
                        {
                            SlotId = s.Slot.SlotId,
                            StartTime = s.Slot.StartTime,
                            EndTime = s.Slot.EndTime
                        },
                        ClassId = s.ClassId,
                        ClassName = s.Class != null ? s.Class.ClassName : null
                    })
                    .ToListAsync();

                return Ok(schedules);
            }
            catch (Exception)
            {
                return StatusCode(500, "Có lỗi xảy ra khi lấy lịch giảng dạy theo ngày");
            }
        }
    }
}
