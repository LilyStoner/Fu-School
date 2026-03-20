using Fu_School.Models;
using Fu_School.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fu_School.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly FuSchoolContext _context;

        public NotificationController(FuSchoolContext context)
        {
            _context = context;
        }

        // POST: api/notification/send
        [HttpPost("send")]
        public async Task<ActionResult<SendNotificationResultDto>> SendNotification([FromBody] SendNotificationRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                return BadRequest("Title không được để trống");

            if (string.IsNullOrWhiteSpace(request.TargetScope))
                return BadRequest("TargetScope không được để trống");

            var recipientIds = await ResolveRecipientIdsAsync(request);
            if (recipientIds.Count == 0)
                return BadRequest("Không tìm thấy người nhận phù hợp");

            var now = DateTime.Now;
            var notifications = recipientIds
                .Select(userId => new Notification
                {
                    UserId = userId,
                    Title = request.Title.Trim(),
                    Content = request.Content,
                    Type = string.IsNullOrWhiteSpace(request.Type) ? "Info" : request.Type,
                    CreatedAt = now,
                    IsRead = false
                })
                .ToList();

            await _context.Notifications.AddRangeAsync(notifications);
            await _context.SaveChangesAsync();

            return Ok(new SendNotificationResultDto
            {
                CreatedCount = notifications.Count,
                TargetScope = request.TargetScope,
                RecipientUserIds = recipientIds.OrderBy(x => x).ToList()
            });
        }

        private async Task<HashSet<int>> ResolveRecipientIdsAsync(SendNotificationRequestDto request)
        {
            var scope = request.TargetScope.Trim().ToLowerInvariant();
            var recipientIds = new HashSet<int>();

            switch (scope)
            {
                case "user":
                    if (request.UserId == null)
                        return recipientIds;

                    if (await _context.Users.AnyAsync(u => u.UserId == request.UserId.Value))
                        recipientIds.Add(request.UserId.Value);
                    break;

                case "users":
                    var ids = request.UserIds?.Distinct().ToList() ?? new List<int>();
                    if (ids.Count == 0)
                        return recipientIds;

                    var validIds = await _context.Users
                        .Where(u => ids.Contains(u.UserId))
                        .Select(u => u.UserId)
                        .ToListAsync();

                    foreach (var id in validIds)
                        recipientIds.Add(id);
                    break;

                case "class":
                    if (request.ClassId == null)
                        return recipientIds;

                    var classStudentIds = await _context.ClassStudents
                        .Where(cs => cs.ClassId == request.ClassId.Value)
                        .Select(cs => cs.UserId)
                        .ToListAsync();

                    foreach (var studentId in classStudentIds)
                        recipientIds.Add(studentId);

                    if (request.IncludeHomeRoomTeacher)
                    {
                        var homeRoomTeacherId = await _context.Classes
                            .Where(c => c.ClassId == request.ClassId.Value)
                            .Select(c => c.HomeRoomTeacherId)
                            .FirstOrDefaultAsync();

                        if (homeRoomTeacherId.HasValue)
                            recipientIds.Add(homeRoomTeacherId.Value);
                    }

                    if (request.IncludeParents)
                    {
                        var parentIds = await _context.StudentParents
                            .Where(sp => classStudentIds.Contains(sp.StudentId))
                            .Select(sp => sp.ParentId)
                            .Distinct()
                            .ToListAsync();

                        foreach (var parentId in parentIds)
                            recipientIds.Add(parentId);
                    }
                    break;

                case "studentandrelated":
                    if (request.StudentId == null)
                        return recipientIds;

                    var studentExists = await _context.Users.AnyAsync(u => u.UserId == request.StudentId.Value);
                    if (!studentExists)
                        return recipientIds;

                    recipientIds.Add(request.StudentId.Value);

                    var studentParentIds = await _context.StudentParents
                        .Where(sp => sp.StudentId == request.StudentId.Value)
                        .Select(sp => sp.ParentId)
                        .ToListAsync();
                    foreach (var parentId in studentParentIds)
                        recipientIds.Add(parentId);

                    if (request.IncludeHomeRoomTeacher)
                    {
                        var classId = await _context.ClassStudents
                            .Where(cs => cs.UserId == request.StudentId.Value)
                            .Select(cs => cs.ClassId)
                            .FirstOrDefaultAsync();

                        if (classId != 0)
                        {
                            var homeRoomTeacherId = await _context.Classes
                                .Where(c => c.ClassId == classId)
                                .Select(c => c.HomeRoomTeacherId)
                                .FirstOrDefaultAsync();

                            if (homeRoomTeacherId.HasValue)
                                recipientIds.Add(homeRoomTeacherId.Value);
                        }
                    }
                    break;

                case "broadcast":
                    var allUserIds = await _context.Users
                        .Select(u => u.UserId)
                        .ToListAsync();
                    foreach (var userId in allUserIds)
                        recipientIds.Add(userId);
                    break;
            }

            return recipientIds;
        }

        // GET: api/notification/user/{userId}
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<List<NotificationDto>>> GetUserNotifications(int userId, [FromQuery] bool unreadOnly = false)
        {
            var query = _context.Notifications
                .Where(n => n.UserId == userId || n.UserId == null); // user-specific + broadcast

            if (unreadOnly)
                query = query.Where(n => !n.IsRead);

            var notifications = await query
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new NotificationDto
                {
                    NotificationId = n.NotificationId,
                    Title = n.Title,
                    Content = n.Content,
                    Type = n.Type,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt
                })
                .ToListAsync();

            return Ok(notifications);
        }

        // GET: api/notification/unread-count/{userId}
        [HttpGet("unread-count/{userId}")]
        public async Task<ActionResult<int>> GetUnreadCount(int userId)
        {
            var count = await _context.Notifications
                .CountAsync(n => (n.UserId == userId || n.UserId == null) && !n.IsRead);
            return Ok(count);
        }

        // PUT: api/notification/{id}/read
        [HttpPut("{id}/read")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var notif = await _context.Notifications.FindAsync(id);
            if (notif == null) return NotFound("Thông báo không tồn tại");

            notif.IsRead = true;
            await _context.SaveChangesAsync();
            return Ok("Đã đánh dấu đã đọc");
        }

        // PUT: api/notification/user/{userId}/read-all
        [HttpPut("user/{userId}/read-all")]
        public async Task<IActionResult> MarkAllAsRead(int userId)
        {
            var notifications = await _context.Notifications
                .Where(n => (n.UserId == userId || n.UserId == null) && !n.IsRead)
                .ToListAsync();

            foreach (var n in notifications)
                n.IsRead = true;

            await _context.SaveChangesAsync();
            return Ok($"Đã đánh dấu đọc {notifications.Count} thông báo");
        }
    }
}
