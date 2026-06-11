using BITE.Core.Entities;

namespace BITE.Api.Dtos
{
    public class MenuDto
    {
        public int Id { get; set; }
        public int RestaurantId { get; set; }
        public required string Title { get; set; }
        public IEnumerable<MenuItem> MenuItemList { get; set; } = [];
    }
}
