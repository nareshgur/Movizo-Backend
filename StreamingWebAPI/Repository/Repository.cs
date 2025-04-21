using Microsoft.EntityFrameworkCore;
using StreamingWebAPI.Repository.IRepository;
using StreamingWebAPI.Data;
using System.Linq.Expressions;

namespace StreamingWebAPI.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly ApplicationDbContext _applicationDbContext;
        private DbSet<T> _dbSet;
        public Repository(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
            _dbSet = _applicationDbContext.Set<T>();
        }
        public async Task<T> CreateAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await SaveChanges();
            return entity;
        }

        public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null, int pageNumber = 0, int pageSize = 5, string? includedProperties = null)
        {
            IQueryable<T> query = _dbSet;
            if(filter != null)
                query = query.Where(filter);
            if(pageNumber > 1)
            {
                int limit = (pageNumber - 1) * pageSize;    
                query = query.Skip(limit).Take(pageSize);
            }
            if (includedProperties != null) {
                foreach (var includedProperty in includedProperties.Split(",", StringSplitOptions.RemoveEmptyEntries)){
                    query = query.Include(includedProperty);
                }
            }
            return await query.ToListAsync();
        }

        public async Task<T> GetAsync(Expression<Func<T, bool>>? filter = null, bool tracked = true, string? includedProperties = null)
        {
            IQueryable<T> query = _dbSet;
            if (filter != null)
                query = query.Where(filter);
            if (!tracked) 
                query.AsNoTracking();
            if (includedProperties != null)
            {
                foreach (var includedProperty in includedProperties.Split(",", StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includedProperty.Trim());
                }
            }
            return await query.FirstOrDefaultAsync();
        }

        public async Task SaveChanges()
        {
            await _applicationDbContext.SaveChangesAsync();
        }

        //public async Task<T> UpdateAsync(T entity)
        //{
        //    _dbSet.Update(entity);
        //    await SaveChanges();
        //    return entity;
        //}

        public async Task DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
            await SaveChanges();
        }
    }
}
