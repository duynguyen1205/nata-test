using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreManagement.API.Behaviors;
using StoreManagement.SERVICE.Abstractions.IForestRegionsServices;
using StoreManagement.SERVICE.Services.ForestRegionsServices;

namespace StoreManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ForestRegionsController : ControllerBase
    {
        private readonly IForestRegionsServices _forestRegionsServices;
        private readonly IGlobalTransactionsBehaviors _globalTransactionsBehaviors;

        public ForestRegionsController(IForestRegionsServices forestRegionsServices,
            IGlobalTransactionsBehaviors globalTransactionsBehaviors)
        {
            _forestRegionsServices = forestRegionsServices;
            _globalTransactionsBehaviors = globalTransactionsBehaviors;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateForest([FromBody] RequestModel.CreateForestRegionRequest request)
        {
            var result =
                await _globalTransactionsBehaviors.ExecuteInTransactionAsync(async () =>
                    await _forestRegionsServices.CreateForest(request));
            return StatusCode(result.StatusCode, result);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAllForest(string? searchTerm, int? pageIndex = 1,
            int? pageSize = 10)
        {
            var result = await _forestRegionsServices.GetAllForest(searchTerm, (int)pageIndex!, (int)pageSize!);
            return StatusCode(result.StatusCode, result);
        }
        
        
        [Authorize(Roles = "Admin")]
        [HttpDelete]
        public async Task<IActionResult> Delete(Guid forestId)
        {
            var result =
                await _globalTransactionsBehaviors.ExecuteInTransactionAsync(async () =>
                    await _forestRegionsServices.DeleteForest(forestId));
            return StatusCode(result.StatusCode, result);
        }
        
        [Authorize]
        [HttpPut]
        public async Task<IActionResult> UpdateUser([FromBody] RequestModel.UpdateForestRegionRequest request)
        {
            
            var result =
                await _globalTransactionsBehaviors.ExecuteInTransactionAsync(async () =>
                    await _forestRegionsServices.UpdateForest(request));
            return StatusCode(result.StatusCode, result);
        }
    }
}