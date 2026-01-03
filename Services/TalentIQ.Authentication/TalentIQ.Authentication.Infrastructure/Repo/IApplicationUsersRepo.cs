using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TalentIQ.Authentication.Infrastructure.Shared;
using TalentIQ.Authentication.Infrastructure.Users;

namespace TalentIQ.Authentication.Infrastructure.Repo
{
    public interface IApplicationUsersRepo
    {
        Task<ApplicationUser?> GetUserByUserName(string userName);
        Task<ApplicationUser?> GetUserByEmail(string email);

        Task<bool> AddApplicationUser(ApplicationUser user, string password, Role role);  
    }
}
