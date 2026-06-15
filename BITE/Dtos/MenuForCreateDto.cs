namespace BITE.Api.Dtos
{
    public class MenuForCreateDto
    {
        public required string Title { get; set; }
        public List<MenuItemForCreateDto> MenuItemList { get; set; } = [];
    }
}
