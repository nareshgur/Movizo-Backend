using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.UserDTOS;

namespace StreamingWebAPI.Repository.IRepository
{
    public interface IUserRepository:IRepository<User>
    {
        Task<User> UpdateUser(User obj);
    }
}
