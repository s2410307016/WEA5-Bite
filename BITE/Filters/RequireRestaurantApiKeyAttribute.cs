using Microsoft.AspNetCore.Mvc;

namespace BITE.Api.Filters
{
    public class RequireRestaurantApiKeyAttribute : TypeFilterAttribute
    {
        public RequireRestaurantApiKeyAttribute()
            : base(typeof(RequireRestaurantApiKeyFilter))
        {
        }
    }
}