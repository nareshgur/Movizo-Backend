using StreamingWebAPI.Helpers;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.AuthDTOS;
using StreamingWebAPI.Models.DTO.UserDTOS;

namespace StreamingWebAPI.Repository.IRepository
{
    public interface IAuthRepository : IRepository<User>
    {
        bool IsUniqueUser(string username);

        Task<TokenDTO> Login(LoginRequestDTO loginRequestDTO);

        Task<ApiResponse> Register(RegistrationRequestDTO registrationRequestDTO);

        Task<TokenDTO> RefreshAccessToken(TokenDTO tokenDTO);

        Task RevokeRefreshToken(TokenDTO tokenDTO);
    }
}
