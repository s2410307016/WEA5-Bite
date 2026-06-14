using System.ComponentModel.DataAnnotations;

namespace BITE.Api.Dtos
{
    public class MenuItemForCreateDto
    {
        public required string Name { get; set; }
        public string? Description { get; set; }
        [Range(0.01, 9999.99)]
        public decimal Price { get; set; }
        public List<IngredientForCreateDto> Ingredients { get; set; } = [];
        public List<CategoryForCreateDto> Categories { get; set; } = [];
    }
}
