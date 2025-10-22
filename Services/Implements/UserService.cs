using AutoMapper;
using identity_service.DTOs.Response;
using identity_service.Repositories.Interfaces;
using identity_service.Services.Interfaces;

namespace identity_service.Services.Implements
{
    public class UserService(IUserRepository userRepository, IMapper mapper) : IUserService
    {
        public async Task<List<UserResponse>> GetAllUserAsync()
        {
            var users = await userRepository.GetAllAsync();
            return mapper.Map<List<UserResponse>>(users);
        }
    }
}
