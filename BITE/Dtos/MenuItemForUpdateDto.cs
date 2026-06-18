using System.ComponentModel.DataAnnotations;

namespace BITE.Api.Dtos
{
    public class MenuItemForUpdateDto
    {
        public required string Name { get; set; }
        public string? Description { get; set; }
        [Range(0.01, 9999.99)]
        public required decimal Price { get; set; }
    }
}
