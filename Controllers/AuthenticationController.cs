using identity_service.DTOs.Request;
using identity_service.DTOs.Response;
using identity_service.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace identity_service.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthenticationController(IAuthenticationService authService) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<ActionResult<ApiResponse<UserResponse>>> CreateUser([FromBody] UserRequest request)
        {
            return new ApiResponse<UserResponse>
            {
                Result = await authService.Register(request),
                Message = "Create new user successfully"
            };
        }

        [HttpPost("login")]
        public async Task<ActionResult<ApiResponse<AuthenticationRepsonse>>> Login(AuthenticationRequest request)
        {
            return new ApiResponse<AuthenticationRepsonse>
            {
                Result = await authService.Login(request),
                Message = "Login successfully"
            };
        }

        [HttpPost("refresh")]
        public async Task<ActionResult<ApiResponse<AuthenticationRepsonse>>> RefreshToken(RefreshTokenRequest request)
        {
            return new ApiResponse<AuthenticationRepsonse>
            {
                Result = await authService.RefreshToken(request),
                Message = "Refresh token successfully"
            };
        }

    }
}
