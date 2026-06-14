using BITE.Api.Dtos;
using BITE.Api.Status;
using BITE.Application.Enums;
using Microsoft.AspNetCore.Mvc;

namespace BITE.Api.Controllers
{
    public class MenuItemsController
    {

        //[HttpPut]
        //[Route("{menuId:int}/items")]
        //public async Task<ActionResult> ReplaceMenuItemsAsync([FromRoute] int restaurantId,
        //                                              [FromRoute] int menuId,
        //                                              [FromBody] MenuItemsForUpdateDto dto)
        //{
        //    var items = dto.Items.ToMenuItemList();

        //    var result = await logic.ReplaceMenuItemsAsync(restaurantId, menuId, items);

        //    return result.Status switch
        //    {
        //        LogicStatus.NotFound => NotFound(StatusInfo.InvalidMenuId(menuId)),
        //        LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidMenu(result.ErrorMessage)),
        //        LogicStatus.Forbidden => Forbid(),
        //        LogicStatus.Success => NoContent(),
        //        _ => StatusCode(StatusCodes.Status500InternalServerError)
        //    };
        //}
    }
}
