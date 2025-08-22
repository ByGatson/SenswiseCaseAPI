using AutoMapper;
using FluentValidation;
using MediatR;
using SenswiseCaseAPI.Domain.Entities;
using SenswiseCaseAPI.Infrastructure.Database.Repositories;
using SenswiseCaseAPI.Infrastructure.Database.UnitOfWork;

namespace SenswiseCaseAPI.Domain.Features.Users.Commands.Update
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IValidator<UpdateUserCommand> _validator;
        private readonly IUserRepository _userRepository;
        public UpdateUserCommandHandler(IUnitOfWork unitOfWork, IUserRepository userRepository, IValidator<UpdateUserCommand> validator, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _userRepository = userRepository;
            _validator = validator;
            _mapper = mapper;
        }
        public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(request, cancellationToken);
            var userEntity = _mapper.Map<User>(request);
            _userRepository.Update(userEntity);
            var response = await _unitOfWork.SaveChangesAsync();
            return response > 0;
        }
    }
}
