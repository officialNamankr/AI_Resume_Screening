using System.Windows.Input;
using MediatR;
using TalentIQ.Authentication.Api.Contract.RegisterUser;
using TalentIQ.Authentication.Core.Shared;

namespace TalentIQ.Authentication.Application.Auth.Command
{
    public class RegisterUserCommand : IRequest<Response>
    {
        public RegisterUserCommand(RegisterDto registerDto)
        {
            RegisterDto = registerDto;
        }

        public RegisterDto RegisterDto { get; }
    }
}
