namespace StoreManagement.SERVICE.Services.ForestRegionsServices;

public static class ResponseModel
{
    public record GetAllForest(
        Guid Id,
        string Name,
        string Address,
        string OwnerName,
        string? FSCCode,
        bool IsActive
    );
}