using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SenswiseCaseAPI.Infrastructure.Database.UnitOfWork;
using SenswiseCaseAPI.Model.Dtos;

namespace SenswiseCaseAPI.Domain.Features.Users.Queries.GetAll
{
    public class GetAllUsersRequestHandler : IRequestHandler<GetAllUsersRequest, List<UserDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllUsersRequestHandler(IMapper mapper, IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<UserDto>> Handle(GetAllUsersRequest request, CancellationToken cancellationToken)
        {
            var users = await _unitOfWork.Context.Users.ToListAsync();
            return _mapper.Map<List<UserDto>>(users);
        }
    }
}
