using MediatR;
using SenswiseCaseAPI.Model.Dtos;

namespace SenswiseCaseAPI.Domain.Features.Users.Queries.GetAll
{
    public record GetAllUsersRequest : IRequest<List<UserDto>>
    {
    }
}
