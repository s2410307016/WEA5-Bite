namespace BITE.Api.Dtos
{
    public class MenuForUpdateDto
    {
        public required string Title { get; set; }
        public List<MenuItemForUpdateDto> MenuItemList { get; set; } = [];
    }
}
