using Role_Based_Access_Control_System.DTOS;
using Role_Based_Access_Control_System.Models;

namespace Role_Based_Access_Control_System.Services
{
    public interface IContentService
    {
        public Task<IList<ContentItem>> Filter(ContentFilterRequest filter);
        public Task<IList<ContentItem>> GetAll();
        public Task<ContentItem> Get(int id);
        public Task<ContentItem> Create(ContentItem item);
        public Task<ContentItem> Update(ContentItem updated);
        public Task<String> Delete(int id);
    }
}
