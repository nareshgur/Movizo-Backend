using System.Linq.Expressions;

namespace StreamingWebAPI.Repository.IRepository
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? filter=null, int pageNumber=0, int pageSize=5, string? includedProperties=null);
        Task<T> GetAsync(Expression<Func<T, bool>>? filter = null, bool tracked=true, string? includedProperties = null);
        Task<T> CreateAsync(T entity);
        //Task<T> UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        Task SaveChanges();
    }
}
