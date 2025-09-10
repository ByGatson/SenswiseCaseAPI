using MediatR;
using Microsoft.AspNetCore.Mvc;
using SenswiseCaseAPI.Domain.Features.Users.Commands.Create;
using SenswiseCaseAPI.Domain.Features.Users.Commands.Delete;
using SenswiseCaseAPI.Domain.Features.Users.Commands.Update;
using SenswiseCaseAPI.Domain.Features.Users.Queries.GetAll;

namespace SenswiseCaseAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class UserController : ControllerBase
    {
        private readonly IMediator _mediatR;

        public UserController(IMediator mediatR)
        {
            _mediatR = mediatR;
        }

        [HttpGet]
        [Route("all")]
        public async Task<IActionResult> GetAll()
        {
            var response = await _mediatR.Send(new GetAllUsersRequest());
            return Ok(response);
        }

        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> Create([FromBody] CreateUserCommand request)
        {
            var response = await _mediatR.Send(request);
            return Ok(response);
        }

        [HttpPut]
        [Route("update")]
        public async Task<IActionResult> Update([FromBody] UpdateUserCommand request)
        {
            var response = await _mediatR.Send(request);
            return Ok(response);
        }

        [HttpDelete]
        [Route("delete/id")]
        public async Task<IActionResult> Delete(int Id)
        {
            var response = await _mediatR.Send(new DeleteUserCommand(Id));
            return Ok(response);
        }
    }
}
