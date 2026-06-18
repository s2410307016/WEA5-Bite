using BITE.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.CodeAnalysis;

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

        public static ProblemDetails InvalidRestaurant(string? detail = null)
        {
            return new ProblemDetails
            {
                Title = "Invalid restaurant",
                Detail = detail ?? $"The restaurant is invalid",
                Status = StatusCodes.Status400BadRequest
            };
        }

        public static ProblemDetails InvalidDeliveryTermsId(int deliveryTerms)
        {
            return new ProblemDetails
            {
                Title = "Invalid deliveryTerms ID",
                Detail = $"DeliveryTerms with ID '{deliveryTerms}' does not exist.",
                Status = StatusCodes.Status404NotFound
            };
        }

        public static ProblemDetails InvalidDeliveryTerms(string? detail = null)
        {
            return new ProblemDetails
            {
                Title = "Invalid delivery terms",
                Detail = detail ?? "The delivery terms are invalid.",
                Status = StatusCodes.Status400BadRequest
            };
        }

        public static ProblemDetails DeliveryTermsAlreadyExists(string? detail = null)
        {
            return new ProblemDetails
            {
                Title = "Delivery terms already exist",
                Detail = detail ?? "Delivery terms for this distance already exist.",
                Status = StatusCodes.Status409Conflict
            };
        }

        public static ProblemDetails InvalidOpeningTimes(string? detail = null)
        {
            return new ProblemDetails
            {
                Title = "Invalid opening time",
                Detail = detail ?? $"The opening time is invalid",
                Status = StatusCodes.Status400BadRequest
            };
        }

        public static ProblemDetails InvalidOpeningTimesId(int openeningTimesId)
        {
            return new ProblemDetails
            {
                Title = "Invalid OpeningTimesId",
                Detail = $"OpeningTime with ID {openeningTimesId} does not exist.",
                Status = StatusCodes.Status400BadRequest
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
                Detail = detail ?? $"The menu is invalid.",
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


        public static ProblemDetails InvalidIngredient(string? detail = null)
        {
            return new ProblemDetails
            {
                Title = "Invalid ingredient",
                Detail = detail ?? "The ingredient is invalid.",
                Status = StatusCodes.Status400BadRequest
            };
        }

        public static ProblemDetails InvalidIngredientId(int ingredientId)
        {
            return new ProblemDetails
            {
                Title = "Invalid ingredient ID",
                Detail = $"Ingredient with ID {ingredientId} does not exist.",
                Status = StatusCodes.Status404NotFound
            };
        }

        public static ProblemDetails InvalidOrder(string? detail = null)
        {
            return new ProblemDetails
            {
                Title = "Invalid order",
                Detail = detail ?? $"The order is invalid.",
                Status = StatusCodes.Status400BadRequest
            };
        }

        public static ProblemDetails InvalidOrderStatus(string? detail = null)
        {
            return new ProblemDetails
            {
                Title = "Invalid order status",
                Detail = detail ?? $"The order status is invalid.",
                Status = StatusCodes.Status400BadRequest
            };
        }

        public static ProblemDetails InvalidCategoryId(int categoryId)
        {
            return new ProblemDetails
            {
                Title = "Invalid category id.",
                Detail = $"Category with id {categoryId} was not found.",
                Status = StatusCodes.Status404NotFound
            };
        }

        public static ProblemDetails InvalidCategory(string? detail)
        {
            return new ProblemDetails
            {
                Title = "Invalid category.",
                Detail = detail,
                Status = StatusCodes.Status400BadRequest
            };
        }

        public static ProblemDetails InvalidMenuItemId(int menuItemId)
        {
            return new ProblemDetails
            {
                Title = "Invalid menu item id.",
                Detail = $"Menu item with id {menuItemId} was not found.",
                Status = StatusCodes.Status404NotFound
            };
        }

        public static ProblemDetails InvalidMenuItem(string? detail = null)
        {
            return new ProblemDetails
            {
                Title = "Invalid menu item",
                Detail = detail ?? "The menu item is invalid.",
                Status = StatusCodes.Status400BadRequest
            };
        }

        public static ProblemDetails InvalidToken()
        {
            return new ProblemDetails
            {
                Title = "Invalid token.",
                Detail = $"The provided token is invalid.",
                Status = StatusCodes.Status400BadRequest
            };
        }

        public static ProblemDetails TokenNotFound()
        {
            return new ProblemDetails
            {
                Title = "Token not found.",
                Detail = "No order was found for the provided token.",
                Status = StatusCodes.Status404NotFound
            };
        }
    }
}
