using AutoMapper;
using identity_service.DTOs.Request;
using identity_service.DTOs.Response;
using identity_service.Entities;

namespace identity_service.Mapper
{
    public class UserMapper : Profile
    {
        public UserMapper() {
            CreateMap<User, UserResponse>();
            CreateMap<UserRequest, User>();
        } 
    }
}
