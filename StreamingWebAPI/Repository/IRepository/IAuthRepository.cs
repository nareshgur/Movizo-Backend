using StreamingWebAPI.Constants;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.AuthDTOS;


namespace StreamingWebAPI.Repository.IRepository
{
    public interface IAuthRepository : IRepository<ApplicationUser>
    {
        bool IsUniqueUser(string username);

        Task<ApiResponse> Login(LoginRequestDTO loginRequestDTO);

        Task<ApiResponse> Register(RegistrationRequestDTO registrationRequestDTO);

        Task<TokenDTO> RefreshAccessToken(TokenDTO tokenDTO);

        Task RevokeRefreshToken(TokenDTO tokenDTO);
    }
}
