using System.ComponentModel.DataAnnotations;

namespace BITE.Api.Dtos
{
    public class MenuItemForCreateDto
    {
        public required string Name { get; set; }
        public string? Description { get; set; }
        [Range(0.01, 9999.99)]
        public required decimal Price { get; set; }
    }
}
