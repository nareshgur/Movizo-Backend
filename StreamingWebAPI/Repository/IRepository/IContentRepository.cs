using StreamingWebAPI.Repository.IRepository;
using StreamingWebAPI.Models;

namespace StreamingWebAPI.Repository.IRepository
{
    public interface IContentRepository:IRepository<Content>
    {
        public Task<Content> UpdateContent(Content content);
    }
}
