using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Role_Based_Access_Control_System.Data;
using Role_Based_Access_Control_System.DTOS;
using Role_Based_Access_Control_System.Models;
using System.Security.Claims;

namespace Role_Based_Access_Control_System.Repositories
{
    public class ContentRepository : IContentRepository
    {
        private readonly ApplicationDbContext _db;

        public ContentRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<ContentItem> Create(ContentItem item)
        {            
            _db.ContentItems.Add(item);
            await _db.SaveChangesAsync();
            return item;
        }

        public async Task<string> Delete(int id)
        {
            try
            {
                var item = await _db.ContentItems.FindAsync(id);
                _db.ContentItems.Remove(item);
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return null;
        }

        public async Task<IList<ContentItem>> Filter(ContentFilterRequest filter)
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

            filter.total = await query.CountAsync();

            return await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();
        }

        public async Task<ContentItem> Get(int id)
        {
            var item = await _db.ContentItems.FindAsync(id);
            return item;
        }

        public async Task<IList<ContentItem>> GetAll()
        {
            var all = await _db.ContentItems.ToListAsync();
            return all;
        }

        public async Task<ContentItem> Update(ContentItem updated)
        {
            var item = _db.ContentItems.Where(c => c.Id == updated.Id).First();
            item.Title = updated.Title;
            item.Body = updated.Body;
            _db.ContentItems.Update(item);
            await _db.SaveChangesAsync();

            return item;

        }
    }
}
