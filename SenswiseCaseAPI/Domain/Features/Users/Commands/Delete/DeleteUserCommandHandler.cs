using MediatR;
using SenswiseCaseAPI.Infrastructure.Database.Repositories;
using SenswiseCaseAPI.Infrastructure.Database.UnitOfWork;

namespace SenswiseCaseAPI.Domain.Features.Users.Commands.Delete
{
    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserRepository _userRepository;
        public DeleteUserCommandHandler(IUnitOfWork unitOfWork, IUserRepository userRepository)
        {
            _unitOfWork = unitOfWork;
            _userRepository = userRepository;
        }
        public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            await _userRepository.RemoveAsync(request.Id);
            var response = await _unitOfWork.SaveChangesAsync();
            return response > 0;
        }
    }
}
