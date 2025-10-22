using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using identity_service.DTOs.Request;
using identity_service.DTOs.Response;
using identity_service.Entities;
using identity_service.Exceptions;
using identity_service.Repositories.Interfaces;
using identity_service.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace identity_service.Services.Implements
{
    public class AuthenticationService(IUserRepository userRepository, IConfiguration configuration, IMapper mapper) : IAuthenticationService
    {
        public async Task<UserResponse> Register(UserRequest request)
        {
            var user = new User(Guid.NewGuid());

            mapper.Map(request, user);
            user.PasswordHash = new PasswordHasher<User>().HashPassword(user, user.PasswordHash);
            await userRepository.AddAsync(user);
            return mapper.Map<UserResponse>(user);
        }
        public async Task<AuthenticationRepsonse> Login(AuthenticationRequest request)
        {
            var user = await userRepository.GetByUsername(request.Username);
            bool isAuthenticated = !(user is null) && new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Success;
            if (!isAuthenticated)
            {
                throw new AppException(ErrorCode.Unauthorized, "Unauthenticated");
            }
            var accessToken = GenerateToken(user);
            var refreshToken = GenerateRefreshToken();
            return new AuthenticationRepsonse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }

        public async Task<AuthenticationRepsonse> RefreshToken(RefreshTokenRequest request)
        {
            var user = await userRepository.GetByIdAsync(request.UserId);
            if(user is null || user.RefreshToken != request.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                throw new AppException(ErrorCode.BadRequest, "invalid refresh token!");
            }
            return new AuthenticationRepsonse
            {
                AccessToken = GenerateToken(user),
                RefreshToken = await GenerateAndSaveRefreshToken(user)
            };
        }

        

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        private async Task<string> GenerateAndSaveRefreshToken(User user)
        {
            var refreshToken = GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddSeconds(72000);
            userRepository.SaveAsync();
            return refreshToken;
        }

        
        private string GenerateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration.GetValue<string>("AppSettings:Token")));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: configuration.GetValue<string>("AppSettings:Issuer"),
                audience: configuration.GetValue<string>("AppSettings:Audience"),
                claims: claims,
                expires: DateTime.UtcNow.AddSeconds(72000),
                signingCredentials: creds
                );
            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }
    }
}
