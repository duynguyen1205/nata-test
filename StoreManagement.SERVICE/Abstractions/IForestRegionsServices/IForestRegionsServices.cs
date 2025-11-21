using StoreManagement.REPOSITORY.Abstractions;
using StoreManagement.SERVICE.Services.Base;
using StoreManagement.SERVICE.Services.ForestRegionsServices;

namespace StoreManagement.SERVICE.Abstractions.IForestRegionsServices;

public interface IForestRegionsServices
{
    Task<Result<string>> CreateForest(RequestModel.CreateForestRegionRequest request);
    Task<Result<string>> UpdateForest( RequestModel.UpdateForestRegionRequest request);
    Task<Result<string>> DeleteForest(Guid forestId);

    Task<Result<PagedResult<ResponseModel.GetAllForest>>> GetAllForest(string? searchTerm, int pageIndex,
        int pageSize);
}