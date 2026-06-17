using BITE.Api.Dtos;
using BITE.Api.Filters;
using BITE.Api.Mapping;
using BITE.Api.Status;
using BITE.Application.Enums;
using BITE.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace BITE.Api.Controllers
{
    [ApiController]
    [Route("api/restaurants/{restaurantId:int}/menus")]
    public class MenusController(IMenuLogic logic) : ControllerBase
    {
        private readonly IMenuLogic logic = logic
            ?? throw new ArgumentNullException(nameof(logic));

        // GET api/restaurants/{restaurantId}/menus

        [HttpGet]
        public async Task<ActionResult<List<MenuDto>>> GetAllMenusAsync(
            [FromRoute, Range(1, int.MaxValue)] int restaurantId)
        {
            var result = await logic.FindMenusByRestaurantIdAsync(restaurantId);

            return result.Status switch
            {
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidRestaurantId(restaurantId)),
                LogicStatus.Success      => Ok(result.Value!.ToMenuDtoList()),
                                       _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        // GET api/restaurants/{restaurantId}/menus/{menuId}

        [HttpGet("{menuId:int}", Name = "GetMenuById")]
        public async Task<ActionResult<MenuDto>> GetMenuByIdAsync(
            [FromRoute, Range(1, int.MaxValue)] int restaurantId,
            [FromRoute, Range(1, int.MaxValue)] int menuId)
        {
            var result = await logic.FindMenuByIdAsync(restaurantId, menuId);

            return result.Status switch
            {
                LogicStatus.NotFound => NotFound(StatusInfo.InvalidMenuId(menuId)),
                LogicStatus.Success  => Ok(result.Value!.ToMenuDto()),
                                   _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        // POST api/restaurants/{restaurantId}/menus/{menuId}
        
        [RequireRestaurantApiKey]
        [HttpPost]
        public async Task<ActionResult<MenuDto>> CreateMenuAsync(
            [FromRoute, Range(1, int.MaxValue)] int restaurantId,
            [FromBody] MenuForCreateDto dto)
        {
            var menu = dto.ToMenu();

            var result = menu.MenuItemList.Count == 0
                ? await logic.CreateMenuAsync(restaurantId, menu)
                : await logic.CreateMenuWithItemsAsync(restaurantId, menu);

            return result.Status switch
            {
                LogicStatus.NotFound      => NotFound(StatusInfo.InvalidRestaurantId(restaurantId)),
                LogicStatus.AlreadyExists => Conflict(StatusInfo.MenuAlreadyExists(restaurantId, dto.Title)),
                LogicStatus.InvalidInput  => BadRequest(StatusInfo.InvalidMenu(result.ErrorMessage)),
                LogicStatus.Forbidden     => Forbid(),
                LogicStatus.Success       => CreatedAtRoute(
                                              routeName: "GetMenuById",
                                              routeValues: new
                                              {
                                                  restaurantId = restaurantId,
                                                  menuId = result.Value!.Id
                                              },
                                              value: result.Value!.ToMenuDto()),
                                        _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        // PATCH api/restaurants/{restaurantId}/menus/{menuId}

        [RequireRestaurantApiKey]
        [HttpPatch("{menuId:int}")]
        public async Task<ActionResult> UpdateMenuTitle(
            [FromRoute, Range(1, int.MaxValue)] int restaurantId,
            [FromRoute, Range(1, int.MaxValue)] int menuId,
            [FromBody] MenuForTitleUpdateDto dto )
        {
            var result = await logic.UpdateMenuTitleAsync(restaurantId, menuId, dto.Title);

            return result.Status switch
            {
                LogicStatus.NotFound      => NotFound(StatusInfo.InvalidMenuId(menuId)),
                LogicStatus.AlreadyExists => Conflict(StatusInfo.MenuAlreadyExists(restaurantId, dto.Title)),
                LogicStatus.InvalidInput  => BadRequest(StatusInfo.InvalidMenu(result.ErrorMessage)),
                LogicStatus.Forbidden     => Forbid(),
                LogicStatus.Success       => NoContent(),
                                        _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        // PUT api/restaurants/{restaurantId}/menus/{menuId}

        [RequireRestaurantApiKey]
        [HttpPut("{menuId:int}")]
        public async Task<ActionResult> UpdateMenuAsync(
            [FromRoute, Range(1, int.MaxValue)] int restaurantId,
            [FromRoute, Range(1, int.MaxValue)] int menuId,
            [FromBody] MenuForUpdateDto dto)
        {
           
            var result = await logic.UpdateMenuAsync(restaurantId, menuId, dto.ToMenu());

            return result.Status switch
            {
                LogicStatus.NotFound     => NotFound(StatusInfo.InvalidMenuId(menuId)),
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidMenu(result.ErrorMessage)),
                LogicStatus.Forbidden    => Forbid(),
                LogicStatus.Success      => NoContent(),
                                       _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        // DELETE api/restaurants/{restaurantId}/menus/{menuId}

        [RequireRestaurantApiKey]
        [HttpDelete]
        [Route("{menuId:int}")]
        public async Task<ActionResult> DeleteMenuAsync(
            [FromRoute, Range(1, int.MaxValue)] int restaurantId,
            [FromRoute, Range(1, int.MaxValue)] int menuId)
        {
            var result = await logic.DeleteMenuAsync(restaurantId, menuId);

            return result.Status switch
            {
                LogicStatus.NotFound     => NotFound(StatusInfo.InvalidMenuId(menuId)),
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidMenu(result.ErrorMessage)),
                LogicStatus.Forbidden    => Forbid(),
                LogicStatus.Success      => NoContent(),
                                       _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }
    }
}
