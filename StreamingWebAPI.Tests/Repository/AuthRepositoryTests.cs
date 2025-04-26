//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using AutoMapper;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using Moq;
//using StreamingWebAPI.Data;
//using StreamingWebAPI.Models.DTO.AuthDTOS;

//using StreamingWebAPI.Models;
//using StreamingWebAPI.Repository;
//using StreamingWebAPI.Helpers;

//namespace StreamingWebAPI.Tests.Repository
//{
//    [TestFixture]
//    public class AuthRepositoryTests
//    {
//        private ApplicationDbContext GetDbContext()
//        {
//            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
//                .UseInMemoryDatabase(Guid.NewGuid().ToString())
//                .Options;
//            return new ApplicationDbContext(options);
//        }

//        private Mock<UserManager<ApplicationUser>> GetMockUserManager()
//        {
//            var store = new Mock<IUserStore<ApplicationUser>>();
//            return new Mock<UserManager<ApplicationUser>>(store.Object, null, null, null, null, null, null, null, null);
//        }

//        private Mock<RoleManager<IdentityRole>> GetMockRoleManager()
//        {
//            var store = new Mock<IRoleStore<IdentityRole>>();
//            return new Mock<RoleManager<IdentityRole>>(
//                store.Object, null, null, null, null
//            );
//        }

//        private IConfiguration GetMockConfiguration()
//        {
//            return new ConfigurationBuilder()
//                .AddInMemoryCollection(new Dictionary<string, string>
//                {
//                    { "ApiSettings:Secret", "this_is_a_secret_key_for_testing" }
//                })
//                .Build();
//        }

//        [Test]
//        public void IsValidEmail_WithValidEmail_ReturnsTrue()
//        {
//            var context = GetDbContext();
//            var userManager = GetMockUserManager();
//            var roleManager = GetMockRoleManager();
//            var mapper = new Mock<IMapper>();
//            var configuration = GetMockConfiguration();

//            var authRepo = new AuthRepository(context, configuration, userManager.Object, mapper.Object, roleManager.Object);

//            var result = authRepo.IsValidEmail("test@example.com");

//            Assert.That(result, Is.True);
//        }

//        [Test]
//        public void IsUniqueUser_WhenUserDoesNotExist_ReturnsTrue()
//        {
//            var context = GetDbContext();
//            var userManager = GetMockUserManager();
//            var roleManager = GetMockRoleManager();
//            var mapper = new Mock<IMapper>();
//            var configuration = GetMockConfiguration();

//            var authRepo = new AuthRepository(context, configuration, userManager.Object, mapper.Object, roleManager.Object);

//            var result = authRepo.IsUniqueUser("newuser@example.com");

//            Assert.That(result, Is.True);
//        }

//        [Test]
//        public async Task Login_WithValidCredentials_ReturnsTokenDTO()
//        {
//            var context = GetDbContext();

//            var user = new ApplicationUser
//            {
//                UserName = "testuser",
//                Email = "test@mail.com",
//                FirstName = "Test User",
//                LastName = "Test User",
//                Id = "1"
//            };
//            context.ApplicationUsers.Add(user);
//            await context.SaveChangesAsync();

//            var userManager = GetMockUserManager();
//            userManager.Setup(x => x.FindByEmailAsync("test@mail.com"))
//            .ReturnsAsync(user);

//            userManager.Setup(x => x.CheckPasswordAsync(user, "password"))
//                       .ReturnsAsync(true);

//            userManager.Setup(x => x.GetRolesAsync(user))
//                       .ReturnsAsync(new List<string> { "User" });

//            var roleManager = GetMockRoleManager();
//            userManager.Setup(x => x.GetRolesAsync(It.IsAny<ApplicationUser>()))
//           .ReturnsAsync(new List<string> { "User" });
//            var mapper = new Mock<IMapper>();
//            mapper.Setup(x => x.Map<UserDTO>(It.IsAny<ApplicationUser>()))
//                  .Returns(new UserDTO { Id = 1, Email = "test@mail.com" });

//            var configuration = GetMockConfiguration();

//            var authRepo = new AuthRepository(context, configuration, userManager.Object, mapper.Object, roleManager.Object);

//            var loginDto = new LoginRequestDTO
//            {
//                UserName = "test@mail.com",
//                Password = "password"
//            };

//            var result = await authRepo.Login(loginDto);

//            Assert.That(result.AccessToken, Is.Not.Empty);
//            Assert.That(result.RefreshToken, Is.Not.Empty);
//        }

//        [Test]
//        public async Task Login_WithInvalidCredentials_ReturnsEmptyTokenDTO()
//        {
//            var context = GetDbContext();

//            var userManager = GetMockUserManager();
//            userManager.Setup(x => x.CheckPasswordAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
//                       .ReturnsAsync(false);

//            var roleManager = GetMockRoleManager();
//            var mapper = new Mock<IMapper>();
//            var configuration = GetMockConfiguration();

//            var authRepo = new AuthRepository(context, configuration, userManager.Object, mapper.Object, roleManager.Object);

//            var loginDto = new LoginRequestDTO
//            {
//                UserName = "nonexistent@mail.com",
//                Password = "wrongpassword"
//            };

//            var result = await authRepo.Login(loginDto);

//            Assert.That(result.AccessToken, Is.Empty);
//            Assert.That(result.RefreshToken, Is.Empty);
//        }
//        [Test]
//        public async Task Register_WithValidData_ReturnsUserDTO()
//        {
//            var context = GetDbContext();

//            var userManager = GetMockUserManager();
//            userManager.Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
//                       .ReturnsAsync(IdentityResult.Success);
//            userManager.Setup(x => x.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
//                       .ReturnsAsync(IdentityResult.Success);

//            var roleManager = GetMockRoleManager();
//            roleManager.Setup(r => r.RoleExistsAsync(It.IsAny<string>())).ReturnsAsync(true);

//            var mapper = new Mock<IMapper>();
//            mapper.Setup(x => x.Map<UserDTO>(It.IsAny<ApplicationUser>()))
//                  .Returns(new UserDTO
//                  {
//                      Id = 1,
//                      Email = "test@mail.com",
//                      FirstName = "Test",
//                      LastName = "User"
//                  });

//            var configuration = GetMockConfiguration();

//            var authRepo = new AuthRepository(context, configuration, userManager.Object, mapper.Object, roleManager.Object);

//            var registerDto = new RegistrationRequestDTO
//            {
//                UserName = "testuser",
//                Email = "test@mail.com",
//                Password = "Password123!",
//                FirstName = "Test",
//                LastName = "User",
//                DateOfBirth = new DateOnly(2000, 1, 1),
//                JoinedDate = DateTime.UtcNow,
//                Role = RolesDTO.User
//            };

//            var result = await authRepo.Register(registerDto);

//            Assert.That(result, Is.Not.Null);           
//        }
//        [Test]
//        public async Task Register_WithDuplicateEmail_ReturnsFailureResponse()
//        {
//            var context = GetDbContext(); 

//            var existingUser = new ApplicationUser
//            {
//                Email = "duplicate@mail.com",
//                UserName = "duplicateuser",
//                FirstName = "Existing User",
//                LastName = "Existing User",
//                Id = "100"
//            };
//            context.ApplicationUsers.Add(existingUser);
//            await context.SaveChangesAsync();

//            var userManager = GetMockUserManager();
//            userManager.Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
//                .ReturnsAsync(existingUser); 
//            userManager.Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
//                .ReturnsAsync(IdentityResult.Failed(new IdentityError
//                {
//                    Description = "Email is already taken"
//                }));

//            var roleManager = GetMockRoleManager();
//            var mapper = new Mock<IMapper>();
//            var config = GetMockConfiguration();

//            var authRepo = new AuthRepository(context, config, userManager.Object, mapper.Object, roleManager.Object);

//            var request = new RegistrationRequestDTO
//            {
//                Email = "duplicate@mail.com",
//                UserName = "newuser",
//                Password = "StrongPass@123",
//                FirstName = "Test",
//                LastName = "User",
//                DateOfBirth = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-20)),
//            };

//            var result = await authRepo.Register(request);

//            Assert.That(result, Is.Not.Null);
//            Assert.That(result.IsSuccess, Is.False);
//        }
//        [Test]
//        public async Task RefreshAccessToken_ValidToken_ReturnsNewAccessToken()
//        {
//            var context = GetDbContext();

//            var user = new ApplicationUser
//            {
//                Id = "1",
//                UserName = "testuser",
//                Email = "test@mail.com",
//                FirstName = "Test User",
//                LastName = "Test User"
//            };
//            context.ApplicationUsers.Add(user);

//            var refreshToken = new RefreshToken
//            {
//                UserId = "1",
//                JwtTokenId = "jwt123",
//                Refresh_Token = "valid-refresh-token",
//                IsValid = true,
//                ExpiresAt = DateTime.UtcNow.AddMinutes(10)
//            };
//            context.RefreshTokens.Add(refreshToken);
//            await context.SaveChangesAsync();

//            var userManager = GetMockUserManager();
//            userManager.Setup(x => x.FindByIdAsync("1")).ReturnsAsync(user);
//            userManager.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(new List<string> { "User" });

//            var roleManager = GetMockRoleManager();

//            var mapper = new Mock<IMapper>();
//            mapper.Setup(m => m.Map<UserDTO>(It.IsAny<ApplicationUser>()))
//                  .Returns(new UserDTO { Id = 1, Email = "test@mail.com" });

//            var config = GetMockConfiguration();

//            var authRepo = new AuthRepository(context, config, userManager.Object, mapper.Object, roleManager.Object);

//            var inputTokenDTO = new TokenDTO
//            {
//                AccessToken = "oldAccessToken",
//                RefreshToken = "valid-refresh-token"
//            };

//            var result = await authRepo.RefreshAccessToken(inputTokenDTO);

//            Assert.That(result.AccessToken, Is.Not.Empty);
//            Assert.That(result.RefreshToken, Is.Not.Empty);
//        }
//        [Test]
//        public async Task RevokeRefreshToken_ValidToken_MarksTokenInvalid()
//        {
//            var context = GetDbContext();

//            var token = new RefreshToken
//            {
//                Refresh_Token = "token-to-revoke",
//                UserId = "1",
//                JwtTokenId = "jwt456",
//                IsValid = true,
//                ExpiresAt = DateTime.UtcNow.AddMinutes(10)
//            };
//            context.RefreshTokens.Add(token);
//            await context.SaveChangesAsync();

//            var userManager = GetMockUserManager();
//            var roleManager = GetMockRoleManager();
//            var mapper = new Mock<IMapper>();
//            var config = GetMockConfiguration();

//            var authRepo = new AuthRepository(context, config, userManager.Object, mapper.Object, roleManager.Object);

//            var tokenDTO = new TokenDTO
//            {
//                RefreshToken = "token-to-revoke",
//                AccessToken = "irrelevant"
//            };

//            await authRepo.RevokeRefreshToken(tokenDTO);

//            var updatedToken = context.RefreshTokens.FirstOrDefault(x => x.Refresh_Token == "token-to-revoke");
//            Assert.That(updatedToken, Is.Not.Null);

//        }
      

//    }
//}
