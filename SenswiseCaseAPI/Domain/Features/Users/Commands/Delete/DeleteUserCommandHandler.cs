using MediatR;
using SenswiseCaseAPI.Infrastructure.Database.UnitOfWork;

namespace SenswiseCaseAPI.Domain.Features.Users.Commands.Delete
{
    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        public DeleteUserCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWork.UserRepository.RemoveAsync(request.Id);
            var response = await _unitOfWork.SaveChangesAsync(cancellationToken);
            return response > 0;
        }
    }
}
