using AutoMapper;
using Azure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using StreamingWebAPI.Data;
using StreamingWebAPI.Helpers;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.AuthDTOS;
using StreamingWebAPI.Models.DTO.UserDTOS;
using StreamingWebAPI.Repository.IRepository;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;

namespace StreamingWebAPI.Repository
{
    public class AuthRepository : Repository<User>, IAuthRepository
    {
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private string secretKey;
        private readonly IMapper _mapper;
        protected ApiResponse _response;
        public AuthRepository(ApplicationDbContext applicationDbContext, IConfiguration configuration, UserManager<ApplicationUser> userManager,
            IMapper mapper, RoleManager<IdentityRole> roleManager) : base(applicationDbContext)
        {
            _configuration = configuration;
            _db = applicationDbContext;
            _userManager = userManager;
            _mapper = mapper;
            secretKey = configuration.GetValue<string>("ApiSettings:Secret");
            _roleManager = roleManager;
            _response = new ApiResponse();
        }

        //public async Task<User> GetUserByEmailAsync(string email)
        //{
        //    return await _dbContext.Users
        //         .FirstOrDefaultAsync(u => u.Email == email);
        //}


        //public async Task<IEnumerable<User>> GetUsersByRoleAsync(RolesDTO role)
        //{
        //    return await _dbContext.Users
        //        .Where(u => u.Role == role)
        //        .ToListAsync();
        //}

        public bool IsUniqueUser(string username)
        {

            var user = _db.ApplicationUsers.FirstOrDefault(x => x.UserName == username);

            if (user == null)
            {
                return true;
            }
            return false;
        }

        public async Task<TokenDTO> Login(LoginRequestDTO loginRequestDTO)
        {
            //var user = await _userManager.FindByNameAsync(loginRequestDTO.UserName);

            //if (user == null)
            //{

            //    Console.WriteLine("User not found.");
            //    return new TokenDTO(); // user not found
            //}

            //bool isValid = await _userManager.CheckPasswordAsync(user, loginRequestDTO.Password);

            //if (!isValid)
            //{
            //    Console.WriteLine("Password is invalid.");
            //    return new TokenDTO(); // password invalid
            //}
            var user = _db.ApplicationUsers
                .FirstOrDefault(u => u.UserName.ToLower() == loginRequestDTO.UserName.ToLower());


            bool isValid = await _userManager.CheckPasswordAsync(user, loginRequestDTO.Password);

            if (user == null || isValid == false)
            {
                return new TokenDTO()
                {
                    AccessToken = ""
                   
                };
            }
            var jwtTokenId = $"JTI{Guid.NewGuid()}";
            var accessToken = await GetAccessToken(user, jwtTokenId);
            var refreshToken = await CreateNewRefreshToken(user.Id, jwtTokenId);
            TokenDTO tokenDTO = new()
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,

            };
            return tokenDTO;
        }
        public async Task<AuthDTO> Register(RegistrationRequestDTO registrationRequestDTO)
        {
            ApplicationUser user = new()
            {
                UserName = registrationRequestDTO.UserName,
                Name = registrationRequestDTO.Name,
                Email = registrationRequestDTO.UserName,
                NormalizedEmail = registrationRequestDTO.UserName.ToUpper()
            };

            try
            {
                var result = await _userManager.CreateAsync(user, registrationRequestDTO.Password);
                if (result.Succeeded)
                {
                    // Ensure the role exists in the role manager
                    var roleName = registrationRequestDTO.Role.ToString();
                    if (! _roleManager.RoleExistsAsync(roleName).GetAwaiter().GetResult())
                    {
                        var roleResult = await _roleManager.CreateAsync(new IdentityRole(roleName));
                        if (!roleResult.Succeeded)
                        {
                            // Handle any issues creating the role
                            _response.StatusCode = HttpStatusCode.BadRequest;
                            _response.IsSuccess = false;
                            _response.ErrorMessages.Add("Failed to create role");
                            return null;
                        }
                    }

                    // Assign role to user
                    var addRoleResult = await _userManager.AddToRoleAsync(user, roleName);
                    if (!addRoleResult.Succeeded)
                    {
                        // Handle any issues adding role to user
                        _response.StatusCode = HttpStatusCode.BadRequest;
                        _response.IsSuccess = false;
                        _response.ErrorMessages.Add("Failed to assign role");
                        return null;
                    }

                    // Save changes to the database
                    await _db.SaveChangesAsync();

                    var userToReturn = _db.ApplicationUsers
                        .FirstOrDefault(u => u.UserName == registrationRequestDTO.UserName);

                    // Map the user to the DTO
                    return _mapper.Map<AuthDTO>(userToReturn);
                }
            }
            catch (Exception ex)
            {
                // Log the error
                _response.StatusCode = HttpStatusCode.InternalServerError;
                _response.IsSuccess = false;
                _response.ErrorMessages.Add("Error while registering: " + ex.Message);
            }

            return new AuthDTO();
        }


        public async Task<string> GetAccessToken(ApplicationUser user, string jwtTokenId)
        {
            //if user was found generae JWT AccessToken
            var roles = await _userManager.GetRolesAsync(user);
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(secretKey);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.Name,user.UserName.ToString()),
                    new Claim(ClaimTypes.Role,roles.FirstOrDefault()),
                    new Claim(JwtRegisteredClaimNames.Jti,jwtTokenId),
                    new Claim(JwtRegisteredClaimNames.Sub,user.Id),
                    new Claim(JwtRegisteredClaimNames.Aud,"dotnetmastery.com")

                }),

                Expires = DateTime.UtcNow.AddMinutes(1),
                Issuer = "https://magicvilla-api.com",
                Audience = "https://test-magic-api.com",
                SigningCredentials = new(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenStr = tokenHandler.WriteToken(token);
            return tokenStr;
        }

        public async Task<TokenDTO> RefreshAccessToken(TokenDTO tokenDTO)
        {
            
            var existingRefreshingToken = await _db.RefreshTokens.FirstOrDefaultAsync(u => u.Refresh_Token == tokenDTO.RefreshToken);
            if (existingRefreshingToken == null)
            {
                return new TokenDTO();
            }

            //compare data from existing refresh and access token provider and if there is any 
            //mismatch then consider it as a fraud
            var isTokenValid = GetAccessTokenData(tokenDTO.AccessToken, existingRefreshingToken.UserId, existingRefreshingToken.JwtTokenId);
            if (!isTokenValid)
            {
                await MarkTokenAsInvalid(existingRefreshingToken);
                return new TokenDTO();
            }

            //when someone tries to use not valid rfresh token,fraud possible
            if (!existingRefreshingToken.IsValid)
            {
                await MarkAllTokenInChainAsInvalid(existingRefreshingToken.UserId, existingRefreshingToken.JwtTokenId);
            }

            //if just expired then mark as invalid and return empty
            if (existingRefreshingToken.ExpiresAt < DateTime.UtcNow)
            {
                await MarkTokenAsInvalid(existingRefreshingToken);
                return new TokenDTO();
            }
            //replace old refresh token with new one with updated expiry date
            var newRefreshToken = await CreateNewRefreshToken(existingRefreshingToken.UserId, existingRefreshingToken.JwtTokenId);

            //revoke existing refresh token
            await MarkTokenAsInvalid(existingRefreshingToken);



            //generate new access token
            var applicationUser = _db.ApplicationUsers.FirstOrDefault(u => u.Id == existingRefreshingToken.UserId);
            if (applicationUser == null)
            {
                return new TokenDTO();
            }
            var newAccessToken = await GetAccessToken(applicationUser, existingRefreshingToken.JwtTokenId);
            return new TokenDTO()
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            };
        }

        public async Task RevokeRefreshToken(TokenDTO tokenDTO)
        {
            var existingRefreshingToken = await _db.RefreshTokens.FirstOrDefaultAsync(r => r.Refresh_Token == tokenDTO.RefreshToken);
            if (existingRefreshingToken == null)
                return;
            var isTokenValid = GetAccessTokenData(tokenDTO.AccessToken, existingRefreshingToken.UserId, existingRefreshingToken.JwtTokenId);
            if (!isTokenValid)
            {

                return;
            }
            await MarkAllTokenInChainAsInvalid(existingRefreshingToken.UserId, existingRefreshingToken.JwtTokenId);
        }


        private async Task<string> CreateNewRefreshToken(string userId, string tokenId)
        {
            RefreshToken refreshToken = new()
            {
                IsValid = true,
                UserId = userId,
                JwtTokenId = tokenId,
                ExpiresAt = DateTime.UtcNow.AddMinutes(2),
                Refresh_Token = Guid.NewGuid() + "-" + Guid.NewGuid(),
            };
            await _db.RefreshTokens.AddAsync(refreshToken);
            await _db.SaveChangesAsync();
            return refreshToken.Refresh_Token;
        }
        private bool GetAccessTokenData(string accessToken, string expectedUserId, string expectedTokenId)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var jwt = tokenHandler.ReadJwtToken(accessToken);
                var jwtTokenId = jwt.Claims.FirstOrDefault(u => u.Type == JwtRegisteredClaimNames.Jti).Value;
                var userId = jwt.Claims.FirstOrDefault(u => u.Type == JwtRegisteredClaimNames.Sub).Value;
                return userId == expectedUserId && jwtTokenId == expectedTokenId;
            }
            catch
            {
                return false;
            }


        }
        private async Task MarkAllTokenInChainAsInvalid(string userId, string tokenId)
        {
            await _db.RefreshTokens.Where(u => u.UserId == userId
               && u.JwtTokenId == tokenId)
                   .ExecuteUpdateAsync(u => u.SetProperty(refreshToken => refreshToken.IsValid, false));


        }
        private Task MarkTokenAsInvalid(RefreshToken refreshToken)
        {


            refreshToken.IsValid = false;
            return _db.SaveChangesAsync();

        }


    }
}
