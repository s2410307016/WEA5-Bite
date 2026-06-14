using System.ComponentModel.DataAnnotations;

namespace BITE.Api.Dtos
{
    public class MenuItemForUpdateDto
    {
        public required string Name { get; set; }
        public string? Description { get; set; }
        [Range(0.01, 9999.99)]
        public decimal Price { get; set; }
        public List<IngredientForUpdateDto> Ingredients { get; set; } = [];
        public List<CategoryForUpdateDto> Categories { get; set; } = [];
    }
}
