using System.ComponentModel.DataAnnotations;

namespace eKyc.API.DTOs
{
    public record UserRequestDto(
        [Required(ErrorMessage = "First name is required")]
        [MinLength(2, ErrorMessage = "First name must be at least 2 characters long")]
        string FirstName,
        string LastName,
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        string Email

        );
}
