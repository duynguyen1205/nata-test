namespace StoreManagement.SERVICE.Services.MaterialTypesServices;

public static class RequestModel
{
    public record CreateMaterialType(
        string Code,
        string Name,
        string Description,
        string Unit
    );

    public record GetMaterialTypeRequestModel(string Name);
}