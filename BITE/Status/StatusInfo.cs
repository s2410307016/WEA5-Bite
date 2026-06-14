using Microsoft.AspNetCore.Mvc;

namespace BITE.Api.Status
{
    public class StatusInfo
    {
        public static ProblemDetails InvalidRestaurantId(int restaurantId)
        {
            return new ProblemDetails
            {
                Title = "Invalid restaurant ID",
                Detail = $"Restaurant with ID '{restaurantId}' does not exist.",
                Status = StatusCodes.Status404NotFound
            };
        }

        public static ProblemDetails RestaurantAlreadyExists(string restaurantName)
        {
            return new ProblemDetails
            {
                Title = "Restaurant already exists",
                Detail = $"Restaurant with name '{restaurantName}' already exists.",
                Status = StatusCodes.Status409Conflict
            };
        }

        public static ProblemDetails MenuAlreadyExists(int restaurantId, string title)
        {
            return new ProblemDetails
            {
                Title = "Menu already exists",
                Detail = $"Menu with title {title} already exists for restaurant with id {restaurantId}",
                Status = StatusCodes.Status409Conflict
            };
        }

        public static ProblemDetails InvalidMenu(string? detail = null)
        {
            return new ProblemDetails
            {
                Title = "Invalid menu",
                Detail = detail ?? $"The menu is invalid",
                Status = StatusCodes.Status400BadRequest
            };
        }

        public static ProblemDetails InvalidMenuId(int menuId)
        {
            return new ProblemDetails
            {
                Title = "Invalid menu ID",
                Detail = $"Menu with ID {menuId} does not exist.",
                Status = StatusCodes.Status404NotFound
            };
        }
    }
}
