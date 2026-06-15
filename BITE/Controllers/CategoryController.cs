using BITE.Api.Dtos;
using BITE.Api.Filters;
using BITE.Api.Mapping;
using BITE.Api.Status;
using BITE.Application.Enums;
using BITE.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BITE.Api.Controllers
{
    [ApiController]
    [Route("api/restaurants/{restaurantId:int}")]
    public class CategoryController(ICategoryLogic logic) : ControllerBase
    {
        private readonly ICategoryLogic logic = logic
            ?? throw new ArgumentNullException(nameof(logic));

        // GET api/restaurants/{restaurantId}/categories

        [HttpGet("categories", Name = "GetAllCategoriesAsync")]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAllCategoriesAsync(
            [FromRoute] int restaurantId)
        {
            var categories = await logic.GetAllCategoriesAsync(restaurantId);

            return Ok(categories.ToCategoryDtoList());
        }

        // GET api/restaurants/{restaurantId}/categories/{categoryId}

        [HttpGet("categories/{categoryId:int}")]
        [ActionName(nameof(GetCategoryByIdAsync))]
        public async Task<ActionResult<CategoryDto>> GetCategoryByIdAsync(
            [FromRoute] int restaurantId,
            [FromRoute] int categoryId)
        {
            var result = await logic.GetCategoryByIdAsync(restaurantId, categoryId);

            return result.Status switch
            {
                LogicStatus.NotFound => NotFound(StatusInfo.InvalidCategoryId(categoryId)),
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidCategory(result.ErrorMessage)),
                LogicStatus.Forbidden => Forbid(),
                LogicStatus.Success => Ok(result.Value!.ToCategoryDto()),

                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        // POST api/restaurants/{restaurantId}/categories

        [RequireRestaurantApiKey]
        [HttpPost("categories")]
        public async Task<ActionResult<CategoryDto>> CreateCategoryAsync(
            [FromRoute] int restaurantId,
            [FromBody] CategoryForCreateDto dto)
        {
            var category = dto.ToCategory();

            var result = await logic.CreateCategoryAsync(restaurantId, category);

            return result.Status switch
            {
                LogicStatus.NotFound => NotFound(StatusInfo.InvalidRestaurantId(restaurantId)),
                LogicStatus.AlreadyExists => Conflict(StatusInfo.InvalidCategory(result.ErrorMessage)),
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidCategory(result.ErrorMessage)),
                LogicStatus.Forbidden => Forbid(),
                LogicStatus.Success => CreatedAtAction(
                    nameof(GetCategoryByIdAsync),
                    new
                    {
                        restaurantId,
                        categoryId = result.Value!.Id
                    },
                    result.Value.ToCategoryDto()),

                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        // PUT api/restaurants/{restaurantId}/categories/{categoryId}

        [RequireRestaurantApiKey]
        [HttpPut("categories/{categoryId:int}")]
        public async Task<ActionResult> UpdateCategoryAsync(
            [FromRoute] int restaurantId,
            [FromRoute] int categoryId,
            [FromBody] CategoryForUpdateDto dto)
        {
            var category = dto.ToCategory();

            var result = await logic.UpdateCategoryAsync(restaurantId, categoryId, category);

            return result.Status switch
            {
                LogicStatus.NotFound => NotFound(StatusInfo.InvalidCategoryId(categoryId)),
                LogicStatus.AlreadyExists => Conflict(StatusInfo.InvalidCategory(result.ErrorMessage)),
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidCategory(result.ErrorMessage)),
                LogicStatus.Forbidden => Forbid(),
                LogicStatus.Success => NoContent(),

                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        // DELETE api/restaurants/{restaurantId}/categories/{categoryId}

        [RequireRestaurantApiKey]
        [HttpDelete("categories/{categoryId:int}")]
        public async Task<ActionResult> DeleteCategoryAsync(
            [FromRoute] int restaurantId,
            [FromRoute] int categoryId)
        {
            var result = await logic.DeleteCategoryAsync(restaurantId, categoryId);

            return result.Status switch
            {
                LogicStatus.NotFound => NotFound(StatusInfo.InvalidCategoryId(categoryId)),
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidCategory(result.ErrorMessage)),
                LogicStatus.Forbidden => Forbid(),
                LogicStatus.Conflict => Conflict(StatusInfo.InvalidCategory(result.ErrorMessage)),
                LogicStatus.Success => NoContent(),

                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        // GET api/restaurants/{restaurantId}/menus/{menuId}/menuItems/{menuItemId}/categories

        [HttpGet("menus/{menuId:int}/menuItems/{menuItemId:int}/categories")]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategoriesForMenuItemAsync(
            [FromRoute] int restaurantId, [FromRoute] int menuId, [FromRoute] int menuItemId)
        {
            var categories = await logic.GetCategoriesForMenuItemAsync(restaurantId, menuId, menuItemId);

            return Ok(categories.ToCategoryDtoList());
        }

        // PUT api/restaurants/{restaurantId}/menus/{menuId}/menuItems/{menuItemId}/categories

        [HttpPut("menus/{menuId:int}/menuItems/{menuItemId:int}/categories")]
        public async Task<ActionResult> ReplaceCategoriesForMenuItemAsync(
                                [FromRoute] int restaurantId,
                                [FromRoute] int menuId,
                                [FromRoute] int menuItemId,
                                [FromBody] CategoryIdsDto dto)
        {
            var result = await logic.ReplaceCategoriesForMenuItemAsync(restaurantId, menuId, menuItemId, dto.CategoryIds);

            return result.Status switch
            {
                LogicStatus.NotFound => NotFound(StatusInfo.InvalidMenuItemId(menuItemId)),
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidCategory(result.ErrorMessage)),
                LogicStatus.Forbidden => Forbid(),
                LogicStatus.Conflict => Conflict(StatusInfo.InvalidCategory(result.ErrorMessage)),
                LogicStatus.Success => NoContent(),

                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }
    }
}