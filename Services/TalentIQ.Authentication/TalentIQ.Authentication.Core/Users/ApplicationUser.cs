using TalentIQ.Authentication.Core.Shared;

namespace TalentIQ.Authentication.Core.Users
{
    public class ApplicationUser
    {
        public required string FirstName { get; set; }
        public required string MiddleName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string UserName { get; set; }
        public required DateOnly DateOfBirth { get; set; }
        public required DateTime CreationTimeStamp { get; set; }
        public required DateTime LastModifiedTimeStamp { get; set; }
        public  string? Password { get; set; }

    }
}
