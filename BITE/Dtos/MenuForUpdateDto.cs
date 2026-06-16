namespace BITE.Api.Dtos
{
    public class MenuForUpdateDto
    {
        public string? Title { get; set; }
        public List<MenuItemForUpdateDto> MenuItemList { get; set; } = [];
    }
}
