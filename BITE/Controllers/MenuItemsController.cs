using BITE.Api.Dtos;
using BITE.Api.Filters;
using BITE.Api.Mapping;
using BITE.Api.Status;
using BITE.Application.Enums;
using Microsoft.AspNetCore.Mvc;

namespace BITE.Api.Controllers
{
    [ApiController]
    [Route("api/restaurants/{restaurantId:int}/menus/{menuId:int}/menuItems")]
    public class MenuItemsController(IMenuItemsLogic logic) : ControllerBase
    {
        [RequireRestaurantApiKey]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MenuItemDto>>> GetAllMenuItemsAsync(
            [FromRoute] int restaurantId,
            [FromRoute] int menuId)
        {
            var result = await logic.GetAllMenuItemsAsync(restaurantId, menuId);

            return result.Status switch
            {
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidMenuItem(result.ErrorMessage)),
                LogicStatus.NotFound => NotFound(StatusInfo.InvalidMenuId(menuId)),
                LogicStatus.Forbidden => Forbid(),
                LogicStatus.Success => Ok(result.Value!.ToMenuItemDtoList()),
                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        [RequireRestaurantApiKey]
        [HttpGet("{menuItemId:int}")]
        [ActionName(nameof(GetMenuItemByIdAsync))]
        public async Task<ActionResult<MenuItemDto>> GetMenuItemByIdAsync(
            [FromRoute] int restaurantId,
            [FromRoute] int menuId,
            [FromRoute] int menuItemId)
        {
            var result = await logic.GetMenuItemByIdAsync(restaurantId, menuId, menuItemId);

            return result.Status switch
            {
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidMenuItem(result.ErrorMessage)),
                LogicStatus.NotFound => NotFound(StatusInfo.InvalidMenuItemId(menuItemId)),
                LogicStatus.Forbidden => Forbid(),
                LogicStatus.Success => Ok(result.Value!.ToMenuItemDto()),
                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        [RequireRestaurantApiKey]
        [HttpPost]
        public async Task<ActionResult<MenuItemDto>> CreateMenuItemAsync(
            [FromRoute] int restaurantId,
            [FromRoute] int menuId,
            [FromBody] MenuItemForCreateDto dto)
        {
            var menuItem = dto.ToMenuItem();

            var result = await logic.CreateMenuItemAsync(restaurantId, menuId, menuItem);

            return result.Status switch
            {
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidMenuItem(result.ErrorMessage)),
                LogicStatus.AlreadyExists => Conflict(StatusInfo.InvalidMenuItem(result.ErrorMessage)),
                LogicStatus.NotFound => NotFound(StatusInfo.InvalidMenuId(menuId)),
                LogicStatus.Forbidden => Forbid(),

                LogicStatus.Success => CreatedAtAction(
                    nameof(GetMenuItemByIdAsync),
                    new
                    {
                        restaurantId,
                        menuId,
                        menuItemId = result.Value!.Id
                    },
                    result.Value.ToMenuItemDto()),

                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        [RequireRestaurantApiKey]
        [HttpPut("{menuItemId:int}")]
        public async Task<ActionResult> UpdateMenuItemAsync(
            [FromRoute] int restaurantId,
            [FromRoute] int menuId,
            [FromRoute] int menuItemId,
            [FromBody] MenuItemForUpdateDto dto)
        {
            var menuItem = dto.ToMenuItem();

            var result = await logic.UpdateMenuItemAsync(restaurantId, menuId, menuItemId, menuItem);

            return result.Status switch
            {
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidMenuItem(result.ErrorMessage)),
                LogicStatus.AlreadyExists => Conflict(StatusInfo.InvalidMenuItem(result.ErrorMessage)),
                LogicStatus.NotFound => NotFound(StatusInfo.InvalidMenuItemId(menuItemId)),
                LogicStatus.Forbidden => Forbid(),
                LogicStatus.Success => NoContent(),
                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        [RequireRestaurantApiKey]
        [HttpDelete("{menuItemId:int}")]
        public async Task<ActionResult> DeleteMenuItemAsync(
            [FromRoute] int restaurantId,
            [FromRoute] int menuId,
            [FromRoute] int menuItemId)
        {
            var result = await logic.DeleteMenuItemAsync(restaurantId, menuId, menuItemId);

            return result.Status switch
            {
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidMenuItem(result.ErrorMessage)),
                LogicStatus.Conflict => Conflict(StatusInfo.InvalidMenuItem(result.ErrorMessage)),
                LogicStatus.NotFound => NotFound(StatusInfo.InvalidMenuItemId(menuItemId)),
                LogicStatus.Forbidden => Forbid(),
                LogicStatus.Success => NoContent(),
                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }
    }
}