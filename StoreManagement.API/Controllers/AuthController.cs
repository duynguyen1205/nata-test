using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StoreManagement.API.Behaviors;
using StoreManagement.SERVICE.Abstractions.IAuthServices;
using StoreManagement.SERVICE.Services.AuthServices;

namespace StoreManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthServices _authServices;
        private readonly IGlobalTransactionsBehaviors _globalTransactionsBehaviors;

        public AuthController(IAuthServices authServices, IGlobalTransactionsBehaviors globalTransactionsBehaviors)
        {
            _authServices = authServices;
            _globalTransactionsBehaviors = globalTransactionsBehaviors;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] RequestModel.LoginRequest request)
        {
            var result =
                await _globalTransactionsBehaviors.ExecuteInTransactionAsync(async () =>
                    await _authServices.Login(request));
            return StatusCode(result.StatusCode, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("register")]
        public async Task<IActionResult> Login([FromBody] RequestModel.RegisterRequest request)
        {
            var result =
                await _globalTransactionsBehaviors.ExecuteInTransactionAsync(async () =>
                    await _authServices.Register(request));
            return StatusCode(result.StatusCode, result);
        }

        [Authorize]
        [HttpPut]
        public async Task<IActionResult> UpdateUser([FromBody] RequestModel.UpdateUser request)
        {
            var userId = User.FindFirst("UserId")?.Value!;
            var result =
                await _globalTransactionsBehaviors.ExecuteInTransactionAsync(async () =>
                    await _authServices.UpdateUser(Guid.Parse(userId), request));
            return StatusCode(result.StatusCode, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete]
        public async Task<IActionResult> Delete(Guid userId)
        {
            var result =
                await _globalTransactionsBehaviors.ExecuteInTransactionAsync(async () =>
                    await _authServices.DeleteUser(userId));
            return StatusCode(result.StatusCode, result);
        }


        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAllUser(string? searchTerm, int? pageIndex = 1,
            int? pageSize = 10)
        {
            var result = await _authServices.GetAllUser(searchTerm, (int)pageIndex!, (int)pageSize!);
            return StatusCode(result.StatusCode, result);
        }

    }
}