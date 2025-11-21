using Microsoft.EntityFrameworkCore;
using StoreManagement.REPOSITORY.Abstractions;
using StoreManagement.REPOSITORY.Entity;
using StoreManagement.SERVICE.Abstractions.IMaterialTypesServices;
using StoreManagement.SERVICE.Services.Base;

namespace StoreManagement.SERVICE.Services.MaterialTypesServices;

public class MaterialTypesServices : IMaterialTypesServices
{
    private readonly IBaseRepository<MaterialTypes, Guid> _materialTypesRepository;

    public MaterialTypesServices(IBaseRepository<MaterialTypes, Guid> materialTypesRepository)
    {
        _materialTypesRepository = materialTypesRepository;
    }

    public async Task<Result<string>> CreateMaterialType(RequestModel.CreateMaterialType requestModel)
    {
        var isExist = await _materialTypesRepository.GetAllWithQuery(x => x.Code == requestModel.Code).FirstOrDefaultAsync();
        if (isExist != null)
        {
            return Result<string>.CreateResult("Already Exist", 400, "");
        }

        var newMaterial = new MaterialTypes
        {
            Id = Guid.NewGuid(),
            Code = requestModel.Code,
            Name = requestModel.Name,
            Unit = requestModel.Unit,
            Description = requestModel.Description
        };
        _materialTypesRepository.AddEntity(newMaterial);
        return Result<string>.CreateResult("Created", 201, "");
    }

    public Task<Result<PagedResult<ResponseModel.GetAllMaterial>>> GetAllMaterial(string? searchTerm, int pageIndex, int pageSize)
    {
        throw new NotImplementedException();
    }
}