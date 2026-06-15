using BITE.Api.Dtos;
using BITE.Api.Filters;
using BITE.Api.Mapping;
using BITE.Api.Status;
using BITE.Application.Enums;
using BITE.Application.Interfaces;
using BITE.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace BITE.Api.Controllers
{
    [ApiController]
    [Route("api/restaurants/{restaurantId:int}/menus/{menuId:int}/menuItems/{menuItemId:int}/ingredients")]
    public class IngredientsController(IIngredientLogic logic) : ControllerBase
    {
        private readonly IIngredientLogic logic = logic
            ?? throw new ArgumentNullException(nameof(logic));

        // GET /api/restaurants/{restaurantId}/menus/{menuId}/menuItems/{menuItemId}/ingredients

        [HttpGet]
        public async Task<ActionResult<IEnumerable<IngredientDto>>> GetAllIngredientsAsync([FromRoute] int restaurantId,
                                                                                           [FromRoute] int menuId,
                                                                                           [FromRoute] int menuItemId)
        {
            var ingredients = await logic.GetAllIngredientsAsync(restaurantId, menuId, menuItemId);

            return Ok(ingredients.ToIngredientDtoList());
        }

        // POST /api/restaurants/{restaurantId}/menus/{menuId}/menuItems/{menuItemId}/ingredients

        [HttpGet("{ingredientId:int}")]
        public async Task<ActionResult<IngredientDto>> GetIngredientById([FromRoute] int restaurantId,
                                                                         [FromRoute] int menuId,
                                                                         [FromRoute] int menuItemId,
                                                                         [FromRoute] int ingredientId)
        {
            var result = await logic.GetIngredientById(restaurantId, menuId, menuItemId, ingredientId);

            return result.Status switch
            {
                LogicStatus.NotFound     => NotFound(StatusInfo.InvalidIngredientId(ingredientId)),
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidIngredient(result.ErrorMessage)),
                LogicStatus.Forbidden    => Forbid(),
                LogicStatus.Success      => Ok(result.Value!.ToIngredientDto()),

                                       _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        [RequireRestaurantApiKey]
        [HttpPost]
        public async Task<ActionResult<IngredientDto>> CreateIngredientAsync([FromRoute] int restaurantId,
                                                                             [FromRoute] int menuId,
                                                                             [FromRoute] int menuItemId,
                                                                             [FromBody] IngredientForCreateDto dto)
        {
            var ingredient = dto.ToIngredient();

            var result = await logic.CreateIngredientAsync(restaurantId, menuId, menuItemId, ingredient);

            var ingredientId = result.Value!.Id;

            return result.Status switch
            {
                LogicStatus.NotFound     => NotFound(StatusInfo.InvalidIngredientId(ingredient.Id)),
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidIngredient(result.ErrorMessage)),
                LogicStatus.Forbidden    => Forbid(),
                LogicStatus.Success      => CreatedAtAction(
                                                actionName: nameof(GetIngredientById),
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
        public async Task<ActionResult> UpdateIngredientAsync([FromRoute] int restaurantId, [FromRoute] int menuId,
                                                [FromRoute] int menuItemId, [FromRoute] int ingredientId, [FromBody] IngredientForUpdateDto dto)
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
                LogicStatus.NotFound => NotFound(StatusInfo.InvalidIngredientId(ingredientId)),
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidIngredient(result.ErrorMessage)),
                LogicStatus.Forbidden => Forbid(),
                LogicStatus.Conflict => Conflict(StatusInfo.InvalidIngredient(result.ErrorMessage)),
                LogicStatus.Success => NoContent(),

                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        // DELETE /api/restaurants/{restaurantId}/menus/{menuId}/menuItems/{menuItemId}/ingredients/{ingredientId}

        [RequireRestaurantApiKey]
        [HttpDelete("{ingredientId:int}")]
        public async Task<ActionResult> DeleteIngredientAsync([FromRoute] int restaurantId, [FromRoute] int menuId,
                                        [FromRoute] int menuItemId, [FromRoute] int ingredientId)
        {
            var result = await logic.DeleteIngredientAsync(
                restaurantId,
                menuId,
                menuItemId,
                ingredientId);

            return result.Status switch
            {
                LogicStatus.NotFound => NotFound(StatusInfo.InvalidIngredientId(ingredientId)),
                LogicStatus.InvalidInput => BadRequest(result.ErrorMessage),
                LogicStatus.Forbidden => Forbid(),
                LogicStatus.Conflict => Conflict(StatusInfo.InvalidIngredient(result.ErrorMessage)),
                LogicStatus.Success => NoContent(),

                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }
    }
}