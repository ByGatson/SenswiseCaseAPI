using AutoMapper;
using SenswiseCaseAPI.Domain.Entities;
using SenswiseCaseAPI.Domain.Features.Users.Commands.Create;
using SenswiseCaseAPI.Domain.Features.Users.Commands.Update;
using SenswiseCaseAPI.Model.Dtos;

namespace SenswiseCaseAPI.Infrastructure.Mapper.UserMapper
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<CreateUserCommand, User>();
            CreateMap<UpdateUserCommand, User>();
            CreateMap<User, UserDto>().ForMember(dest => dest.FullName, opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"));
        }
    }
}
