using Microsoft.EntityFrameworkCore;
using StoreManagement.REPOSITORY.Abstractions;
using StoreManagement.REPOSITORY.Entity;
using StoreManagement.SERVICE.Abstractions.IForestRegionsServices;
using StoreManagement.SERVICE.Services.Base;

namespace StoreManagement.SERVICE.Services.ForestRegionsServices;

public class ForestRegionsServices : IForestRegionsServices
{
    private readonly IBaseRepository<ForestRegions, Guid> _forestRegionsRepository;

    public ForestRegionsServices(IBaseRepository<ForestRegions, Guid> forestRegionsRepository)
    {
        _forestRegionsRepository = forestRegionsRepository;
    }

    public async Task<Result<string>> CreateForest(RequestModel.CreateForestRegionRequest request)
    {
        var isExist = await _forestRegionsRepository.GetAllWithQuery(x => x.Name == request.Name).FirstOrDefaultAsync();
        if (isExist != null)
        {
            return Result<string>.CreateResult("Already Exist", 400, "");
        }

        var newForest = new ForestRegions
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Address = request.Address,
            FSCCode = request.FSCCode,
            OwnerName = request.OwnerName
        };
        _forestRegionsRepository.AddEntity(newForest);
        return Result<string>.CreateResult("Success", 200, "");
    }

    public async Task<Result<string>> UpdateForest(RequestModel.UpdateForestRegionRequest request)
    {
        var forest = await _forestRegionsRepository.GetAllWithQuery(x => x.Id == request.ForestId).FirstOrDefaultAsync();
        if (forest == null)
        {
            return Result<string>.CreateResult("Forest Not Found", 404, "");
        }

        if (request.Name != null && request.Name != forest.Name)
        {
            forest.Name = request.Name;
        }

        if (request.Address != null && request.Address != forest.Address)
        {
            forest.Address = request.Address;
        }

        if (request.FSCCode != null && request.FSCCode != forest.FSCCode)
        {
            var isExist = await _forestRegionsRepository.GetAllWithQuery(x => x.FSCCode == request.FSCCode).FirstOrDefaultAsync();
            if (isExist != null)
            {
                return Result<string>.CreateResult("FSCCode Already Exist", 400, "");
            }

            forest.FSCCode = request.FSCCode;
        }

        if (request.OwnerName != null && request.OwnerName != forest.OwnerName)
        {
            forest.OwnerName = request.OwnerName;
        }

        _forestRegionsRepository.UpdateEntity(forest);
        return Result<string>.CreateResult("Success", 200, "");
    }

    public async Task<Result<string>> DeleteForest(Guid forestId)
    {
        var forest = await _forestRegionsRepository.GetAllWithQuery(x => x.Id == forestId).FirstOrDefaultAsync();
        if (forest == null)
        {
            return Result<string>.CreateResult("Forest Not Found", 404, "");
        }

        forest.IsActive = false;
        _forestRegionsRepository.UpdateEntity(forest);
        return Result<string>.CreateResult("Success", 200, "");
    }

    public async Task<Result<PagedResult<ResponseModel.GetAllForest>>> GetAllForest(string? searchTerm, int pageIndex, int pageSize)
    {

        var query = _forestRegionsRepository.GetAllWithQuery();
        if (searchTerm != null)
        {
            query = query.Where(x => x.Name.Contains(searchTerm)
                                     || x.OwnerName.Contains(searchTerm)
                                     || x.Address.Contains(searchTerm));
        }

        var listResult = await PagedResult<ForestRegions>.CreateAsync(query, pageIndex, pageSize);
        var resultList = listResult.Items.Select(forest => new ResponseModel.GetAllForest
        (
            forest.Id,
            forest.Name,
            forest.Address,
            forest.OwnerName,
            forest.FSCCode,
            forest.IsActive
        )).ToList();

        var result = new PagedResult<ResponseModel.GetAllForest>(resultList, listResult.PageIndex,
            listResult.PageSize, listResult.TotalCount);

        return Result<PagedResult<ResponseModel.GetAllForest>>.CreateResult("Get all Successfully", 200, result);

    }
}