namespace StoreManagement.SERVICE.Services.MaterialTypesServices;

public static class ResponseModel
{
    public record GetAllMaterial(
        Guid Id,
        string Name,
        string Address,
        string OwnerName,
        string? FSCCode,
        bool IsActive
    );
}