using AutoMapper;
using MediatR;
using SenswiseCaseAPI.Infrastructure.Database.Repositories;
using SenswiseCaseAPI.Model.Dtos;

namespace SenswiseCaseAPI.Domain.Features.Users.Queries.GetAll
{
    public class GetAllUsersRequestHandler : IRequestHandler<GetAllUsersRequest, List<UserDto>>
    {
        private readonly IUserRepository _repository;
        private readonly IMapper _mapper;

        public GetAllUsersRequestHandler(IUserRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<UserDto>> Handle(GetAllUsersRequest request, CancellationToken cancellationToken)
        {
            var users = await _repository.GetAllAsync();
            return _mapper.Map<List<UserDto>>(users);
        }
    }
}
