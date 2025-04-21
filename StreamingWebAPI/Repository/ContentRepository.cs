using Microsoft.EntityFrameworkCore;
using StreamingWebAPI.Data;
using StreamingWebAPI.Models;
using StreamingWebAPI.Repository.IRepository;

namespace StreamingWebAPI.Repository
{
    public class ContentRepository : Repository<Content>, IContentRepository
    {
        private readonly ApplicationDbContext _context;
        public ContentRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
            _context = applicationDbContext;
        }
        public async Task<Content> UpdateContent(Content obj)
        {
            var updatedObj = _context.Contents.Update(obj);
            await _context.SaveChangesAsync();
            return updatedObj.Entity;
        }
    }
}
