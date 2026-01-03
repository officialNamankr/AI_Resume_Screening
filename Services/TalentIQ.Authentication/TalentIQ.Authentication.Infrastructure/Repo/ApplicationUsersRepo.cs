using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TalentIQ.Authentication.Infrastructure.Shared;
using TalentIQ.Authentication.Infrastructure.Users;
using ApplicationInfraUser = TalentIQ.Authentication.Infrastructure.Users.ApplicationUser;

namespace TalentIQ.Authentication.Infrastructure.Repo
{
    public class ApplicationUsersRepo : IApplicationUsersRepo
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
         
        public ApplicationUsersRepo(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<bool> AddApplicationUser(ApplicationInfraUser user,string password, Role role)
        {
            var result = await _userManager.CreateAsync(user,password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user,role.ToString());
                return true;
            }
            return false;
        }

        public async Task<ApplicationInfraUser?> GetUserByEmail(string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return null;
            return user;
        }

        public async Task<ApplicationInfraUser?> GetUserByUserName(string userName)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userName);
            if (user == null) return null;
            return user;
        }
    }
}
