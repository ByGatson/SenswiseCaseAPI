using MediatR;

namespace SenswiseCaseAPI.Domain.Features.Users.Commands.Create
{
    public record CreateUserCommand(string FirstName, string LastName, string Email, string Address) : IRequest<bool>
    {
    }
}
