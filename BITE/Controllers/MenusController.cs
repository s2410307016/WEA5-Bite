using BITE.Api.Dtos;
using BITE.Api.Mapping;
using BITE.Api.Status;
using BITE.Application.Enums;
using BITE.Application.Interfaces;
using BITE.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace BITE.Api.Controllers
{
    [ApiController]
    [Route("api/restaurants/{restaurantId:int}/menus")]
    public class MenusController(IMenuLogic logic) : ControllerBase
    {
        private readonly IMenuLogic logic = logic
            ?? throw new ArgumentNullException(nameof(logic));

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MenuDto>>> GetAllMenusAsync(
                                                                [FromRoute] int restaurantId)
        {
            var menus = await logic.FindMenusByRestaurantIdAsync(restaurantId);

            return Ok(menus.ToMenuDtoEnumeration());
        }

        [HttpGet]
        [Route("{menuId:int}")]
        public async Task<ActionResult<MenuDto>> GetMenuByIdAsync([FromRoute] int restaurantId, [FromRoute] int menuId)
        {
            var menu = await logic.FindMenuByIdAsync(restaurantId, menuId);

            if (menu == null)
            {
                return NotFound();
            }

            return Ok(menu.ToMenuDto());
        }

        [HttpPost]
        public async Task<ActionResult<MenuDto>> CreateMenuAsync([FromRoute] int restaurantId, [FromBody] MenuDto menuDto)
        {
            var menu = menuDto.ToMenu();

            var result = await logic.CreateMenuAsync(restaurantId, menu);

            return result.Status switch
            {
                LogicStatus.NotFound      => NotFound(StatusInfo.InvalidRestaurantId(restaurantId)),
                LogicStatus.AlreadyExists => Conflict(StatusInfo.MenuAlreadyExists(restaurantId, menuDto.Title)),
                LogicStatus.InvalidInput  => BadRequest(StatusInfo.InvalidMenu(result.ErrorMessage)),
                LogicStatus.Forbidden     => Forbid(),  
                LogicStatus.Success       => CreatedAtAction(
                                              actionName:  nameof(GetMenuByIdAsync),
                                              routeValues: new { menuId = menu.Id },
                                              value:       menu.ToMenuDto()),
                                        _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }
    }
}
