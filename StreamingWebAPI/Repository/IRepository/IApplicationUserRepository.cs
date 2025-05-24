using StreamingWebAPI.Models;

namespace StreamingWebAPI.Repository.IRepository
{
    public interface IApplicationUserRepository:IRepository<ApplicationUser>
    {
        Task<ApplicationUser> UpdateUser(ApplicationUser obj);
        Task<ApplicationUser> UpdatePassword(ApplicationUser obj, string password);
    }
}
