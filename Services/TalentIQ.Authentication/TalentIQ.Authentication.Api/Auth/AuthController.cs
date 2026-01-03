using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TalentIQ.Authentication.Api.Contract.RegisterUser;
using TalentIQ.Authentication.Application.Auth.Command;
using TalentIQ.Authentication.Core.Shared;

namespace TalentIQ.Authentication.Api.Auth
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<Response> RegisterAsync([FromBody] RegisterDto registerData)
        {
            var command = new RegisterUserCommand(registerData);
            var result = await _mediator.Send(command);
            return result;
        }

        //[HttpPost]
        //public async Task<Response> LoginAsync([FromBody] RegisterDto registerData)
        //{
        //    var command = new RegisterUserCommand(registerData);
        //    var result = await _mediator.Send(command);
        //    return result;
        //}
    }
}
