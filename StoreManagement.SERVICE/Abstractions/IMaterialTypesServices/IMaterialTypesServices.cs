using StoreManagement.REPOSITORY.Abstractions;
using StoreManagement.SERVICE.Services.Base;
using StoreManagement.SERVICE.Services.MaterialTypesServices;

namespace StoreManagement.SERVICE.Abstractions.IMaterialTypesServices;

public interface IMaterialTypesServices
{
    Task<Result<string>> CreateMaterialType(RequestModel.CreateMaterialType requestModel);
    Task<Result<PagedResult<ResponseModel.GetAllMaterial>>> GetAllMaterial(string? searchTerm, int pageIndex,
        int pageSize);
}