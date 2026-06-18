using BITE.Api.Dtos;
using BITE.Api.Filters;
using BITE.Api.Mapping;
using BITE.Api.Status;
using BITE.Application.Enums;
using BITE.Application.Interfaces;
using BITE.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace BITE.Api.Controllers
{
    [ApiController]
    [Route("api/restaurants/{restaurantId:int}/menus/{menuId:int}/menuItems/{menuItemId:int}/ingredients")]
    public class IngredientsController(IIngredientLogic logic) : ControllerBase
    {
        private readonly IIngredientLogic logic = logic
            ?? throw new ArgumentNullException(nameof(logic));

        // GET /api/restaurants/{restaurantId}/menus/{menuId}/menuItems/{menuItemId}/ingredients

        [RequireRestaurantApiKey]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<IngredientDto>>> GetAllIngredientsAsync(
            [FromRoute, Range(1, int.MaxValue)] int restaurantId,
            [FromRoute, Range(1, int.MaxValue)] int menuId,
            [FromRoute, Range(1, int.MaxValue)] int menuItemId)
        {
            var ingredients = await logic.GetAllIngredientsAsync(restaurantId, menuId, menuItemId);

            return Ok(ingredients.ToIngredientDtoList());
        }

        // POST /api/restaurants/{restaurantId}/menus/{menuId}/menuItems/{menuItemId}/ingredients/{ingredientId}

        [RequireRestaurantApiKey]
        [HttpGet("{ingredientId:int}")]
        [ActionName(nameof(GetIngredientByIdAsync))]
        public async Task<ActionResult<IngredientDto>> GetIngredientByIdAsync(
            [FromRoute, Range(1, int.MaxValue)] int restaurantId,
            [FromRoute, Range(1, int.MaxValue)] int menuId,
            [FromRoute, Range(1, int.MaxValue)] int menuItemId,
            [FromRoute, Range(1, int.MaxValue)] int ingredientId)
        {
            var result = await logic.GetIngredientById(restaurantId, menuId, menuItemId, ingredientId);

            return result.Status switch
            {
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidIngredient(result.ErrorMessage)),
                LogicStatus.NotFound     => NotFound(StatusInfo.InvalidIngredientId(ingredientId)),
                LogicStatus.Forbidden    => Forbid(),
                LogicStatus.Success      => Ok(result.Value!.ToIngredientDto()),

                                       _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        // POST /api/restaurants/{restaurantId}/menus/{menuId}/menuItems/{menuItemId}/ingredients

        [RequireRestaurantApiKey]
        [HttpPost]
        public async Task<ActionResult<IngredientDto>> CreateIngredientAsync(
            [FromRoute, Range(1, int.MaxValue)] int restaurantId,
            [FromRoute, Range(1, int.MaxValue)] int menuId,
            [FromRoute, Range(1, int.MaxValue)] int menuItemId,
            [FromBody] IngredientForCreateDto dto)
        {
            var ingredient = dto.ToIngredient();

            var result = await logic.CreateIngredientAsync(restaurantId, menuId, menuItemId, ingredient);

            var ingredientId = result.Value!.Id;

            return result.Status switch
            {
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidIngredient(result.ErrorMessage)),
                LogicStatus.NotFound     => NotFound(StatusInfo.InvalidIngredientId(ingredient.Id)),
                LogicStatus.Forbidden    => Forbid(),
                LogicStatus.Success      => CreatedAtAction(
                                                actionName: nameof(GetIngredientByIdAsync),
                                                routeValues: new
                                                {
                                                    restaurantId,
                                                    menuId,
                                                    menuItemId,
                                                    ingredientId
                                                },
                                                value: result.Value!.ToIngredientDto()),
                                       _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        // PUT /api/restaurants/{restaurantId}/menus/{menuId}/menuItems/{menuItemId}/ingredients/{ingredientId}

        [RequireRestaurantApiKey]
        [HttpPut("{ingredientId:int}")]
        public async Task<ActionResult> UpdateIngredientAsync(
            [FromRoute, Range(1, int.MaxValue)] int restaurantId,
            [FromRoute, Range(1, int.MaxValue)] int menuId,
            [FromRoute, Range(1, int.MaxValue)] int menuItemId,
            [FromRoute, Range(1, int.MaxValue)] int ingredientId,
            [FromBody] IngredientForUpdateDto dto)
        {
            var ingredient = dto.ToIngredient();

            var result = await logic.UpdateIngredientAsync(
                restaurantId,
                menuId,
                menuItemId,
                ingredientId,
                ingredient);

            return result.Status switch
            {
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidIngredient(result.ErrorMessage)),
                LogicStatus.Conflict     => Conflict(StatusInfo.InvalidIngredient(result.ErrorMessage)),
                LogicStatus.NotFound     => NotFound(StatusInfo.InvalidIngredientId(ingredientId)),
                LogicStatus.Forbidden    => Forbid(),
                LogicStatus.Success      => NoContent(),
                                       _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        // DELETE /api/restaurants/{restaurantId}/menus/{menuId}/menuItems/{menuItemId}/ingredients/{ingredientId}

        [RequireRestaurantApiKey]
        [HttpDelete("{ingredientId:int}")]
        public async Task<ActionResult> DeleteIngredientAsync(
            [FromRoute, Range(1, int.MaxValue)] int restaurantId,
            [FromRoute, Range(1, int.MaxValue)] int menuId,
            [FromRoute, Range(1, int.MaxValue)] int menuItemId,
            [FromRoute, Range(1, int.MaxValue)] int ingredientId)
        {
            var result = await logic.DeleteIngredientAsync(
                restaurantId,
                menuId,
                menuItemId,
                ingredientId);

            return result.Status switch
            {
                LogicStatus.InvalidInput => BadRequest(result.ErrorMessage),
                LogicStatus.NotFound     => NotFound(StatusInfo.InvalidIngredientId(ingredientId)),
                LogicStatus.Conflict     => Conflict(StatusInfo.InvalidIngredient(result.ErrorMessage)),
                LogicStatus.Forbidden    => Forbid(),
                LogicStatus.Success      => NoContent(),
                                       _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }
    }
}