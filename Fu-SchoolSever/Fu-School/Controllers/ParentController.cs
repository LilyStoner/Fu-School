using Fu_School.Models;
using Fu_School.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fu_School.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ParentController : ControllerBase
    {
        private readonly FuSchoolContext _context;

        public ParentController(FuSchoolContext context)
        {
            _context = context;
        }

        // GET: api/parent/{parentId}/children
        [HttpGet("{parentId}/children")]
        public async Task<ActionResult<List<UserDto>>> GetChildren(int parentId)
        {
            var children = await _context.StudentParents
                .Where(sp => sp.ParentId == parentId)
                .Include(sp => sp.Student)
                .ThenInclude(s => s.UserRoles)
                .ThenInclude(ur => ur.Role)
                .Select(sp => new UserDto
                {
                    UserId = sp.Student.UserId,
                    Phone = sp.Student.Phone,
                    FullName = sp.Student.FullName,
                    Email = sp.Student.Email,
                    AvatarUrl = sp.Student.AvatarUrl,
                    Roles = sp.Student.UserRoles.Select(ur => ur.Role!.RoleName).ToList()
                })
                .ToListAsync();

            return Ok(children);
        }

        // GET: api/parent/{parentId}/child/{studentId}/summary
        // Returns a quick summary of the child's status
        [HttpGet("{parentId}/child/{studentId}/summary")]
        public async Task<ActionResult> GetChildSummary(int parentId, int studentId)
        {
            // Verify relationship
            var link = await _context.StudentParents
                .AnyAsync(sp => sp.ParentId == parentId && sp.StudentId == studentId);
            
            if (!link) return Unauthorized("Ban khong phai phu huynh cua hoc sinh nay");

            var unreadNotifs = await _context.Notifications
                .CountAsync(n => n.UserId == studentId && !n.IsRead);

            var overdueAssignments = await _context.Assignments
                .CountAsync(a => a.Class!.ClassStudents.Any(cs => cs.UserId == studentId) && a.DueDate < DateOnly.FromDateTime(DateTime.Now));

            var unpaidTuition = await _context.TuitionPayments
                .AnyAsync(p => p.UserId == studentId && p.Status != "Paid");

            return Ok(new
            {
                UnreadNotifications = unreadNotifs,
                OverdueAssignments = overdueAssignments,
                HasUnpaidTuition = unpaidTuition
            });
        }
    }
}
