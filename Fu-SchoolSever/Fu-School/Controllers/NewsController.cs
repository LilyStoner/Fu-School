using Fu_School.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fu_School.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NewsController : ControllerBase
    {
        private readonly FuSchoolContext _context;

        public NewsController(FuSchoolContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<NewsDto>>> GetAllNews()
        {
            try
            {
                var news = await _context.News
                    .OrderByDescending(n => n.PublishDate)
                    .Select(n => new NewsDto
                    {
                        NewsId = n.NewsId,
                        Title = n.Title,
                        Content = n.Content,
                        PublishDate = n.PublishDate
                    })
                    .ToListAsync();

                return Ok(news);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Có l?i x?y ra khi l?y danh sách tin t?c");
            }
        }

        [HttpGet("{newsId}")]
        public async Task<ActionResult<NewsDto>> GetNewsById(int newsId)
        {
            try
            {
                var news = await _context.News
                    .Where(n => n.NewsId == newsId)
                    .Select(n => new NewsDto
                    {
                        NewsId = n.NewsId,
                        Title = n.Title,
                        Content = n.Content,
                        PublishDate = n.PublishDate
                    })
                    .FirstOrDefaultAsync();

                if (news == null)
                {
                    return NotFound("Không t?m th?y tin t?c");
                }

                return Ok(news);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Có l?i x?y ra khi l?y chi ti?t tin t?c");
            }
        }

        [HttpGet("latest/{count}")]
        public async Task<ActionResult<IEnumerable<NewsDto>>> GetLatestNews(int count = 5)
        {
            try
            {
                var news = await _context.News
                    .OrderByDescending(n => n.PublishDate)
                    .Take(count)
                    .Select(n => new NewsDto
                    {
                        NewsId = n.NewsId,
                        Title = n.Title,
                        Content = n.Content,
                        PublishDate = n.PublishDate
                    })
                    .ToListAsync();

                return Ok(news);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Có l?i x?y ra khi l?y tin t?c m?i nh?t");
            }
        }
    }

    public class NewsDto
    {
        public int NewsId { get; set; }
        public string Title { get; set; } = null!;
        public string? Content { get; set; }
        public DateTime? PublishDate { get; set; }
    }
}