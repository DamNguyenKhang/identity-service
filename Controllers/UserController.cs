using identity_service.DTOs.Response;
using identity_service.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace identity_service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IUserService userService) : ControllerBase
    {
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<UserResponse>>>> GetAllUser()
        {
            return new ApiResponse<List<UserResponse>>
            {
                Result = await userService.GetAllUserAsync(),
                Message = "Get list users successfully"
            };
        }
    }
}
