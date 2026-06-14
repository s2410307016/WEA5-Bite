namespace BITE.Api.Dtos
{
    public class MenuForUpdateDto
    {
        public required string Title { get; set; }
        public List<MenuItemDto> MenuItemList { get; set; } = [];
    }
}
