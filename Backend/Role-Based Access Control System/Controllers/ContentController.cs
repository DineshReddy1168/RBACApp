using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Role_Based_Access_Control_System.Data;
using Role_Based_Access_Control_System.DTOS;
using Role_Based_Access_Control_System.Models;
using System.Security.Claims;

namespace Role_Based_Access_Control_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContentController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public ContentController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet("filter")]
        [Authorize]
        public async Task<IActionResult> Filter([FromQuery] ContentFilterRequest filter)
        {
            var query = _db.ContentItems.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                string searchLower = filter.Search.ToLower();
                query = query.Where(c =>
                    c.Title.ToLower().Contains(searchLower) ||
                    c.CreatedBy.ToLower().Contains(searchLower));
            }

            if (filter.FromDate.HasValue)
            {
                query = query.Where(c => c.CreatedAt >= filter.FromDate.Value);
            }

            if (filter.ToDate.HasValue)
            {
                query = query.Where(c => c.CreatedAt <= filter.ToDate.Value);
            }

            var total = await query.CountAsync();

            var items = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return Ok(new
            {
                items,
                page = filter.Page,
                pageSize = filter.PageSize,
                totalPages = (int)Math.Ceiling(total / (double)filter.PageSize),
                totalItems = total
            });
        }

        // You can optionally remove or keep the old GetAll, Get, Create, Update, Delete methods
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            var all = await _db.ContentItems.ToListAsync();
            return Ok(all);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _db.ContentItems.FindAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Editor")]
        public async Task<IActionResult> Create([FromBody] ContentItem item)
        {
            var usernameClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(usernameClaim))
            {
                return Unauthorized(new { message = "Could not identify the authenticated user for creation." });
            }
            item.CreatedBy = usernameClaim;
            item.CreatedAt = DateTime.UtcNow;

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _db.ContentItems.Add(item);
            await _db.SaveChangesAsync();
            return Ok(item);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Editor")]
        public async Task<IActionResult> Update(int id, [FromBody] ContentItem updated)
        {
            var item = await _db.ContentItems.FindAsync(id);
            if (item == null) return NotFound();

            item.Title = updated.Title;
            item.Body = updated.Body;

            await _db.SaveChangesAsync();
            return Ok(item);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.ContentItems.FindAsync(id);
            if (item == null) return NotFound();
            _db.ContentItems.Remove(item);
            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}
