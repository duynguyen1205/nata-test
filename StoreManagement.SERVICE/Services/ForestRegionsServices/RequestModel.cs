using System.ComponentModel.DataAnnotations;

namespace StoreManagement.SERVICE.Services.ForestRegionsServices;

public static class RequestModel
{
    public record CreateForestRegionRequest(
        [Required]
        [StringLength(30, MinimumLength = 5, ErrorMessage = "Name must be between 5 and 10 characters.")]
        string Name,
        [Required]
        [StringLength(30, MinimumLength = 5, ErrorMessage = "Owner name must be between 5 and 10 characters.")]
        string OwnerName,
        [Required]
        [StringLength(30, MinimumLength = 5, ErrorMessage = "User name must be between 5 and 10 characters.")]
        string Address,
        [StringLength(30, MinimumLength = 5, ErrorMessage = "User name must be between 5 and 10 characters.")]
        string? FSCCode
    );

    public record UpdateForestRegionRequest(
        [StringLength(30, MinimumLength = 5, ErrorMessage = "Name must be between 5 and 10 characters.")]
        string? Name,
        [StringLength(30, MinimumLength = 5, ErrorMessage = "Owner name must be between 5 and 10 characters.")]
        string? OwnerName,
        [StringLength(30, MinimumLength = 5, ErrorMessage = "User name must be between 5 and 10 characters.")]
        string? Address,
        [StringLength(30, MinimumLength = 5, ErrorMessage = "User name must be between 5 and 10 characters.")]
        string? FSCCode,
        Guid ForestId
    );

}