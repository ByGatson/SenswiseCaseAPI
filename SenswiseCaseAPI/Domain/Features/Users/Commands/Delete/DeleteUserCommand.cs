using MediatR;

namespace SenswiseCaseAPI.Domain.Features.Users.Commands.Delete
{
    public record DeleteUserCommand(int Id) : IRequest<bool>
    {
    }
}
