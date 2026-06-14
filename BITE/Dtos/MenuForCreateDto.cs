namespace BITE.Api.Dtos
{
    public class MenuForCreateDto
    {
        public required string Title { get; set; }
        public List<MenuItemDto> MenuItemList { get; set; } = [];
    }
}
