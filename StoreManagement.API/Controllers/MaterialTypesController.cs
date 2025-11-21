using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreManagement.API.Behaviors;
using StoreManagement.SERVICE.Abstractions.IMaterialTypesServices;
using StoreManagement.SERVICE.Services.MaterialTypesServices;

namespace StoreManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaterialTypesController : ControllerBase
    {
        private readonly IMaterialTypesServices _materialTypesRepository;
        private readonly IGlobalTransactionsBehaviors _globalTransactionsBehaviors;

        public MaterialTypesController(IMaterialTypesServices materialTypesRepository,
            IGlobalTransactionsBehaviors globalTransactionsBehaviors)
        {
            _materialTypesRepository = materialTypesRepository;
            _globalTransactionsBehaviors = globalTransactionsBehaviors;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateMaterial([FromBody] RequestModel.CreateMaterialType request)
        {
            var result =
                await _globalTransactionsBehaviors.ExecuteInTransactionAsync(async () =>
                    await _materialTypesRepository.CreateMaterialType(request));
            return StatusCode(result.StatusCode, result);
        }
        
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAllForest(string? searchTerm, int? pageIndex = 1,
            int? pageSize = 10)
        {
            var result = await _materialTypesRepository.GetAllMaterial(searchTerm, (int)pageIndex!, (int)pageSize!);
            return StatusCode(result.StatusCode, result);
        }
    }
}