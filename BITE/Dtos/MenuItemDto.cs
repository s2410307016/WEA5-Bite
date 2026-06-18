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
        public required decimal Price { get; set; }
        public List<IngredientDto> Ingredients { get; set; } = [];
        public List<CategoryDto> Categories { get; set; } = [];
    }
}
