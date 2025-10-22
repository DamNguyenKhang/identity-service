using identity_service.DTOs.Response;

namespace identity_service.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<UserResponse>> GetAllUserAsync();
    }
}
