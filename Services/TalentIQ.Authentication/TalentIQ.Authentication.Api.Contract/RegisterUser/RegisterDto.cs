using System.ComponentModel.DataAnnotations;
using TalentIQ.Authentication.Core.Shared;

namespace TalentIQ.Authentication.Api.Contract.RegisterUser
{
    public class RegisterDto :IValidatableObject
    {
        public  string? MiddleName { get; set; }
        [Required(ErrorMessage = "Date of birth is required.")]
        public required DateOnly DateOfBirth { get; set; }
        [Required(ErrorMessage = "First name is required.")]
        public required string FirstName { get; set; }
        public  string? LastName { get; set; }
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public required string Email { get; set; }
        [Required(ErrorMessage = "Password is required.")]
        public required string Password { get; set; }
        [Required(ErrorMessage = "Confirm password is required.")]
        public required string ConfirmPassword { get; set; }
        [EnumDataType(typeof(Role), ErrorMessage = "Invalid role")]
        public Role Role { get; set; } = Role.Candidate;
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // Password and ConfirmPassword must match
            if (!string.Equals(Password, ConfirmPassword, StringComparison.Ordinal))
            {
                yield return new ValidationResult(
                    "Password and Confirm Password must match.",
                    new[] { nameof(Password), nameof(ConfirmPassword) });
            }

            // DateOfBirth must be at least 18 years ago
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var age = today.Year - DateOfBirth.Year;
            if (DateOfBirth.AddYears(age) > today)
                age--;

            if (age < 18)
            {
                yield return new ValidationResult(
                    "You must be at least 18 years old.",
                    new[] { nameof(DateOfBirth) });
            }
        }
    }
}
