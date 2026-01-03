using TalentIQ.Authentication.Core.Shared;
using TalentIQ.Authentication.Core.Users;
using TalentIQ.Authentication.Infrastructure.Repo;
using TalentIQ.Authentication.Infrastructure.Shared;
using ApplicationUserInfra =  TalentIQ.Authentication.Infrastructure.Users.ApplicationUser;
using Role = TalentIQ.Authentication.Core.Shared.Role;

namespace TalentIQ.Authentication.Core.Services
{
    public class ApplicationUserService : IApplicationUserService
    {
        private readonly IApplicationUsersRepo _applicationUserRepo;
        Response _response;
        public ApplicationUserService(
            IApplicationUsersRepo applicationUserRepo
            ) 
        {
            _applicationUserRepo = applicationUserRepo;
            this._response = new Response();
        }
        //public ApplicationUser? ToCore(ApplicationUserInfra infraUser)
        //{
        //    if (infraUser == null) return null;
        //    var coreUser = new ApplicationUser
        //    {
        //        UserName = infraUser.UserName!,
        //        Email = infraUser.Email!,
        //        FirstName = infraUser.FirstName,
        //        MiddleName = infraUser.MiddleName,
        //        LastName = infraUser.LastName,
        //        DateOfBirth =infraUser.DateOfBirth,
        //        CreationTimeStamp = infraUser.CreationTimeStamp,
        //        LastModifiedTimeStamp = infraUser.LastModifiedTimeStamp,
        //        Role = infraUser.Role
        //    };
        //    return coreUser;
        //}
        public  ApplicationUserInfra ToInfra(ApplicationUser coreUser)
        {
            var infraUser = new ApplicationUserInfra
            {
                UserName = coreUser.UserName!,
                Email = coreUser.Email!,
                FirstName = coreUser.FirstName,
                MiddleName = coreUser.MiddleName,
                LastName = coreUser.LastName,
                DateOfBirth = coreUser.DateOfBirth,
                CreationTimeStamp = coreUser.CreationTimeStamp,
                LastModifiedTimeStamp = coreUser.LastModifiedTimeStamp
            };
            return infraUser;
        }


        public async Task<bool> CheckUserExistByEmail(string email)
        {
            var user = await _applicationUserRepo.GetUserByEmail(email);
            return user != null;
        }

        public async Task<bool> CheckUserExistByUserName(string userName)
        {
            var user = await _applicationUserRepo.GetUserByUserName(userName);
            return user != null;
        }

        public async Task<Response> CreateUser(ApplicationUser user, Role role)
        {
            var userAlreadyExits = await CheckUserExistByEmail(user.Email) || await CheckUserExistByUserName(user.UserName);
            if (userAlreadyExits)
            {

                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { "Username or Email already exits" };
                return _response;
            }
            var userAdded = await _applicationUserRepo.AddApplicationUser(ToInfra(user),user.Password!,(TalentIQ.Authentication.Infrastructure.Shared.Role)role);
            if (userAdded)
            {

                _response.IsSuccess = true;
                _response.DisplayMessage = "User created successfully";
            }
            else
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = ["Failed to create user"];
            }
            return _response;
        }

        //public Task<bool> CreateUser(ApplicationUser user)
        //{
        //    // Implementation for creating a user goes here.
        //    // This is a placeholder implementation.
        //    if(user == null)
        //    {
        //        return false;
        //    }


        //    return true;
        //}
    }
}
