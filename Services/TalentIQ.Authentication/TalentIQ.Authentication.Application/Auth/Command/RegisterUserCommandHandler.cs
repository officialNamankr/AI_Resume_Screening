using MediatR;
using TalentIQ.Authentication.Core.Services;
using TalentIQ.Authentication.Core.Shared;
using TalentIQ.Authentication.Core.Users;

namespace TalentIQ.Authentication.Application.Auth.Command
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Response>
    {
        private readonly ApplicationUserService _applicationUserService;
        public RegisterUserCommandHandler(ApplicationUserService applicationUserService)
        {
            _applicationUserService = applicationUserService;
        }
        public async Task<Response> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var registerUserDto = request.RegisterDto;
            var user = new ApplicationUser
            {
                UserName = registerUserDto.Email.Trim(),
                Email = registerUserDto.Email.Trim(),
                FirstName = registerUserDto.FirstName.Trim(),
                MiddleName = registerUserDto.MiddleName?.Trim() ?? string.Empty, // Ensure non-null value
                LastName = registerUserDto.LastName?.Trim() ?? string.Empty, // Ensure non-null value
                DateOfBirth = registerUserDto.DateOfBirth,
                CreationTimeStamp = DateTime.UtcNow,
                LastModifiedTimeStamp = DateTime.UtcNow,
                Password = registerUserDto.Password
            };
            return await _applicationUserService.CreateUser(user,registerUserDto.Role);
        }
    }
}
