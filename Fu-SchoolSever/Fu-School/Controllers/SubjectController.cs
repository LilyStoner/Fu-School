using Fu_School.Models;
using Fu_School.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fu_School.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubjectController : ControllerBase
    {
        private readonly FuSchoolContext _context;
        public SubjectController(FuSchoolContext context) => _context = context;

        // GET: api/subject
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var subjects = await _context.Subjects
                .OrderBy(s => s.SubjectName)
                .Select(s => new SubjectDto { SubjectId = s.SubjectId, SubjectCode = s.SubjectCode, SubjectName = s.SubjectName })
                .ToListAsync();
            return Ok(subjects);
        }
    }
}