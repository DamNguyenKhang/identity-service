using identity_service.DTOs.Request;
using identity_service.DTOs.Response;

namespace identity_service.Services.Interfaces
{
    public interface IAuthenticationService
    {
        Task<UserResponse> Register(UserRequest request);
        Task<AuthenticationRepsonse> Login(AuthenticationRequest request);
        Task<AuthenticationRepsonse> RefreshToken(RefreshTokenRequest request);
    }
}
