using MediatR;

namespace SenswiseCaseAPI.Domain.Features.Users.Commands.Update
{
    public record UpdateUserCommand(int Id, string FirstName, string LastName, string Email, string Address) : IRequest<bool>
    {
    }
}
