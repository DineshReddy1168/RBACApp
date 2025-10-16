using Role_Based_Access_Control_System.DTOS;
using Role_Based_Access_Control_System.Models;
using Role_Based_Access_Control_System.Repositories;
using System.Reflection.Metadata.Ecma335;

namespace Role_Based_Access_Control_System.Services
{
    public class ContentService : IContentService
    {
        private readonly IContentRepository _contentRepository;

        public ContentService(IContentRepository contentRepository)
        {
            _contentRepository = contentRepository;
        }

        public async Task<ContentItem> Create(ContentItem item)
        {
            return await _contentRepository.Create(item);
        }

        public async Task<string> Delete(int id)
        {
            return await _contentRepository.Delete(id);
        }

        public async Task<IList<ContentItem>> Filter(ContentFilterRequest filter)
        {
            return await _contentRepository.Filter(filter);
        }

        public async Task<ContentItem> Get(int id)
        {
            return await _contentRepository.Get(id);
        }

        public async Task<IList<ContentItem>> GetAll()
        {
            return await _contentRepository.GetAll();
        }

        public async Task<ContentItem> Update(ContentItem updated)
        {
            return await _contentRepository.Update(updated);
        }
    }
}
