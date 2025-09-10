using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SenswiseCaseAPI.Infrastructure.Database.UnitOfWork;
using SenswiseCaseAPI.Model.Dtos;

namespace SenswiseCaseAPI.Domain.Features.Users.Queries.GetAll
{
    public class GetAllUsersRequestHandler : IRequestHandler<GetAllUsersRequest, List<UserDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _memoryCache;
        public GetAllUsersRequestHandler(IMapper mapper, IUnitOfWork unitOfWork, IMemoryCache memoryCache)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _memoryCache = memoryCache;
        }

        public async Task<List<UserDto>> Handle(GetAllUsersRequest request, CancellationToken cancellationToken)
        {
            var users = await _memoryCache.GetOrCreateAsync("userList", async entry =>
            {
                var data = await _unitOfWork.Context.Users.ToListAsync();
                entry.SetValue(data);
                return entry.Value;
            });
            return _mapper.Map<List<UserDto>>(users);
        }
    }
}
