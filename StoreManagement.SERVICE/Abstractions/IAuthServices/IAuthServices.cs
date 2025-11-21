using StoreManagement.REPOSITORY.Abstractions;
using StoreManagement.SERVICE.Services.AuthServices;
using StoreManagement.SERVICE.Services.Base;

namespace StoreManagement.SERVICE.Abstractions.IAuthServices;

public interface IAuthServices
{
    Task<Result<string>> Login(RequestModel.LoginRequest loginRequest);
    Task<Result<string>> Register(RequestModel.RegisterRequest registerRequest);
    Task<Result<string>> UpdateUser(Guid userId, RequestModel.UpdateUser updateUser);
    Task<Result<string>> DeleteUser(Guid userId);

    Task<Result<PagedResult<ResponseModel.GetAllUser>>> GetAllUser(string? searchTerm, int pageIndex,
        int pageSize);
}