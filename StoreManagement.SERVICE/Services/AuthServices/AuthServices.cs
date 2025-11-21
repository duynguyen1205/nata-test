using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using StoreManagement.REPOSITORY.Abstractions;
using StoreManagement.REPOSITORY.Entity;
using StoreManagement.SERVICE.Abstractions.IAuthServices;
using StoreManagement.SERVICE.Abstractions.IJwtServices;
using StoreManagement.SERVICE.Abstractions.IPasswordHasherServices;
using StoreManagement.SERVICE.Services.Base;

namespace StoreManagement.SERVICE.Services.AuthServices;

public class AuthServices : IAuthServices
{
    private readonly IBaseRepository<User, Guid> _userRepository;
    private readonly IPasswordHasherServices _passwordHasherService;
    private readonly IJwtServices _jwtTokenService;
    private readonly IBaseRepository<Role, Guid> _roleRepository;

    public AuthServices(IBaseRepository<User, Guid> userRepository,
        IPasswordHasherServices passwordHasherService, IJwtServices jwtTokenService, IBaseRepository<Role, Guid> roleRepository)
    {
        _userRepository = userRepository;
        _passwordHasherService = passwordHasherService;
        _jwtTokenService = jwtTokenService;
        _roleRepository = roleRepository;
    }

    private static readonly TimeZoneInfo VietnamTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");

    public async Task<Result<string>> Login(RequestModel.LoginRequest loginRequest)
    {
        var user = await _userRepository.GetSingle(x => x.UserName == loginRequest.Username, x => x.Role);
        if (user == null)
        {
            return Result<string>.CreateResult("User not found", 400, "");
        }

        if (!_passwordHasherService.VerifyPassword(loginRequest.Password, user.PasswordHash))
        {
            return Result<string>.CreateResult("Invalid password", 400, "");
        }

        var claims = new List<Claim>(6)
        {
            new(ClaimTypes.Role, user.Role.Name),
            new("Role", user.Role.Name),
            new("UserId", user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Expired,
                TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow.AddMinutes(120), VietnamTimeZone).ToString())
        };

        var token = _jwtTokenService.GenerateAccessToken(claims);

        return Result<string>.CreateResult(
            "Login successfully",
            200,
            token);
    }

    public async Task<Result<string>> Register(RequestModel.RegisterRequest registerRequest)
    {
        var user = await _userRepository.GetSingle(x => x.UserName == registerRequest.UserName, x => x.Role);
        if (user != null)
        {
            return Result<string>.CreateResult("User already exist", 400, "");
        }

        var role = await _roleRepository.GetAllWithQuery(x => x.Name == "User").FirstOrDefaultAsync();
        if (role == null)
        {
            return Result<string>.CreateResult("Role not found", 400, "");
        }

        var newUser = new User
        {
            Id = Guid.NewGuid(),
            UserName = registerRequest.UserName,
            PasswordHash = _passwordHasherService.HashPassword(registerRequest.Password),
            RoleId = role.Id,
            IsActive = true,
            FullName = registerRequest.FullName
        };
        _userRepository.AddEntity(newUser);
        return Result<string>.CreateResult("User successfully created", 200, "");
    }

    public async Task<Result<string>> UpdateUser(Guid userId, RequestModel.UpdateUser updateUser)
    {
        var user = await _userRepository.GetSingle(x => x.Id == userId);
        if (user == null)
        {
            return Result<string>.CreateResult("User not found", 400, "");
        }

        if (updateUser.FullName != null && updateUser.FullName != user.FullName)
        {
            user.FullName = updateUser.FullName;
        }

        if (updateUser.NewPassword != null)
        {
            user.PasswordHash = _passwordHasherService.HashPassword(updateUser.NewPassword);
        }

        _userRepository.UpdateEntity(user);
        return Result<string>.CreateResult("User successfully updated", 200, "");
    }

    public async Task<Result<string>> DeleteUser(Guid userId)
    {
        var user = await _userRepository.GetSingle(x => x.Id == userId);
        if (user == null)
        {
            return Result<string>.CreateResult("User not found", 400, "");
        }

        user.IsActive = false;
        _userRepository.UpdateEntity(user);
        return Result<string>.CreateResult("User successfully deleted", 200, "");
    }

    public async Task<Result<PagedResult<ResponseModel.GetAllUser>>> GetAllUser(string? searchTerm, int pageIndex, int pageSize)
    {
        var query = _userRepository.GetAllWithQuery(x => x.IsDeleted == false);
        query = query.Include(x => x.Role);
        if (searchTerm != null)
        {
            query = query.Where(x => x.FullName.Contains(searchTerm));
        }

        var listResult = await PagedResult<User>.CreateAsync(query, pageIndex, pageSize);
        var resultList = listResult.Items.Select(user => new ResponseModel.GetAllUser
        (
            user.Id,
            user.UserName,
            user.FullName,
            user.CreatedAt
        )).ToList();

        var result = new PagedResult<ResponseModel.GetAllUser>(resultList, listResult.PageIndex,
            listResult.PageSize, listResult.TotalCount);

        return Result<PagedResult<ResponseModel.GetAllUser>>.CreateResult("Get all Successfully", 200, result);
    }


}