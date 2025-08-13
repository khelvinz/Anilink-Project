using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AniLink.ViewModels
{
    public class RegisterViewModel : IValidatableObject
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [MinLength(5, ErrorMessage = "Password must be at least 5 characters.")]
        public string Password { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "Please select a role")]
        public string Role { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; }

        [StringLength(255)]
        public string Location { get; set; }

        [StringLength(50)]
        public string Contact { get; set; }

        [StringLength(255)]
        public string Address { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Role == "Farmer" && string.IsNullOrWhiteSpace(Location))
            {
                yield return new ValidationResult("The Location field is required for Farmer.", new[] { nameof(Location) });
            }

            if (Role == "Buyer" && string.IsNullOrWhiteSpace(Address))
            {
                yield return new ValidationResult("The Address field is required for Buyer.", new[] { nameof(Address) });
            }
            // Add other conditional validations if needed
        }
    }
}
