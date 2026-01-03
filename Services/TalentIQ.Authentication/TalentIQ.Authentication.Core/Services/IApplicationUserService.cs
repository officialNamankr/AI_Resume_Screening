using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TalentIQ.Authentication.Core.Shared;
using TalentIQ.Authentication.Core.Users;
using TalentIQ.Authentication.Infrastructure.Shared;
using Role = TalentIQ.Authentication.Core.Shared.Role;

namespace TalentIQ.Authentication.Core.Services
{
    public interface IApplicationUserService
    {
        Task<bool> CheckUserExistByEmail(string email);
        Task<bool> CheckUserExistByUserName(string userName);

        Task<Response> CreateUser(ApplicationUser user, Role role);

    }
}
