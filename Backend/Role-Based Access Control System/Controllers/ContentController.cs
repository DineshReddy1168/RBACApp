using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Role_Based_Access_Control_System.Data;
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