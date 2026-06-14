using System.ComponentModel.DataAnnotations;

namespace BITE.Api.Dtos
{
    public class MenuItemDto
    {
        public int Id { get; set; }
        public int MenuId { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        [Range(0.01, 9999.99)]
        public decimal Price { get; set; }
        public List<IngredientDto> Ingredients { get; set; } = [];
        public List<MenuItemCategoryDto> Categories { get; set; } = [];
    }
}
