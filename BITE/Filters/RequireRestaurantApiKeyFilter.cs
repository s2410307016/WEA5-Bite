using BITE.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BITE.Api.Filters
{
    public class RequireRestaurantApiKeyFilter : IAsyncActionFilter
    {
        private readonly IApiKeyService apiKeyService;

        public RequireRestaurantApiKeyFilter(IApiKeyService apiKeyService)
        {
            this.apiKeyService = apiKeyService
                ?? throw new ArgumentNullException(nameof(apiKeyService));
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            if (!context.ActionArguments.TryGetValue("restaurantId", out var restaurantIdValue)
                || restaurantIdValue is not int restaurantId)
            {
                context.Result = new BadRequestObjectResult("Missing restaurantId.");
                return;
            }

            if (!context.HttpContext.Request.Headers.TryGetValue("X-Api-Key", out var apiKeyHeader))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            string apiKey = apiKeyHeader.ToString();

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            bool isValid = await apiKeyService.IsValidForRestaurantAsync(
                restaurantId,
                apiKey);

            if (!isValid)
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            await next();
        }
    }
}