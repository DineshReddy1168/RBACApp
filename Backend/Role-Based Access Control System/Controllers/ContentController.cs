using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Role_Based_Access_Control_System.Data;
using Role_Based_Access_Control_System.DTOS;
using Role_Based_Access_Control_System.Models;
using Role_Based_Access_Control_System.Services;
using System.Security.Claims;

namespace Role_Based_Access_Control_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContentController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IContentService _contentService;


        public ContentController(ApplicationDbContext db, IContentService contentService)
        {
            _db = db;
            _contentService = contentService;
        }

        [HttpGet("filter")]
        [Authorize]
        public async Task<IActionResult> Filter([FromQuery] ContentFilterRequest filter)
        {
            var items = await _contentService.Filter(filter);

            return Ok(new
            {
                items,
                page = filter.Page,
                pageSize = filter.PageSize,
                totalPages = (int)Math.Ceiling(filter.total / (double)filter.PageSize),
                totalItems = filter.total
            });
        }
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            var all = await _contentService.GetAll();
            return Ok(all);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _contentService.Get(id);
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
            
            var itemDto = await _contentService.Create(item);
            return Ok(itemDto);
        }

        [HttpPut]
        [Authorize(Roles = "Admin,Editor")]
        public async Task<IActionResult> Update([FromBody] ContentItem updated)
        {
            var item = await _contentService.Update(updated);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _contentService.Delete(id);
            return Ok();
        }
    }
}
