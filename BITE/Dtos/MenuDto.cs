namespace BITE.Api.Dtos
{
    public class MenuDto
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public List<MenuItemDto> MenuItemList { get; set; } = [];
    }
}
