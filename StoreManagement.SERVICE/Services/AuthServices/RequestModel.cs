using System.ComponentModel.DataAnnotations;

namespace StoreManagement.SERVICE.Services.AuthServices;

public static class RequestModel
{
    public record LoginRequest(
        [Required]
        string Username,
        [Required]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*\W).+$",
            ErrorMessage = "Password must contain at least one uppercase letter and one special character.")]
        string Password
    );


    public record RegisterRequest(
        [Required]
        [StringLength(30, MinimumLength = 5, ErrorMessage = "Full name must be between 5 and 20 characters.")]
        [RegularExpression(@"^[\p{L}\s]+$", ErrorMessage = "Full name can only contain letters and spaces.")]
        string FullName,
        [Required]
        [StringLength(30, MinimumLength = 5, ErrorMessage = "User name must be between 5 and 10 characters.")]
        string UserName,
        [Required]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*\W).+$",
            ErrorMessage = "Password must contain at least one uppercase letter and one special character.")]
        string Password
    );

    public record UpdateUser(
        [StringLength(30, MinimumLength = 5, ErrorMessage = "Full name must be between 5 and 20 characters.")]
        [RegularExpression(@"^[\p{L}\s]+$", ErrorMessage = "Full name can only contain letters and spaces.")]
        string? FullName,
        [RegularExpression(@"^(?=.*[A-Z])(?=.*\W).+$",
            ErrorMessage = "New Password must contain at least one uppercase letter and one special character.")]
        string? NewPassword
    );
}