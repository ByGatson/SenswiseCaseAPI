using AutoMapper;
using FluentValidation;
using MediatR;
using SenswiseCaseAPI.Domain.Entities;
using SenswiseCaseAPI.Infrastructure.Database.Repositories;
using SenswiseCaseAPI.Infrastructure.Database.UnitOfWork;

namespace SenswiseCaseAPI.Domain.Features.Users.Commands.Create
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateUserCommand> _validator;
        private readonly IUserRepository _userRepository;
        public CreateUserCommandHandler(IUnitOfWork unitOfWork, IUserRepository userRepository, IValidator<CreateUserCommand> validator, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _userRepository = userRepository;
            _validator = validator;
            _mapper = mapper;
        }

        public async Task<bool> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(request, cancellationToken);
            var userEntity = _mapper.Map<User>(request);
            await _userRepository.AddAsync(userEntity);
            var response = await _unitOfWork.SaveChangesAsync();
            return response > 0;
        }
    }
}
