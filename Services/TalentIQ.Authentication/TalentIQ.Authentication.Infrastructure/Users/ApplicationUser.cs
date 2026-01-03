using Microsoft.AspNetCore.Identity;
using TalentIQ.Authentication.Infrastructure.Shared;

namespace TalentIQ.Authentication.Infrastructure.Users
{
    public class ApplicationUser : IdentityUser
    {
        public required string MiddleName { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required DateOnly DateOfBirth { get; set; }
        public required DateTime CreationTimeStamp { get; set; }
        public required DateTime LastModifiedTimeStamp { get; set; }
    }
}
