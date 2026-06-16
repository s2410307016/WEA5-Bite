namespace BITE.Api.Dtos
{
    public class OrderItemDto
    {
        public int? MenuItemId { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public required int Quantity { get; set; }
        public required decimal Price { get; set; }
    }
}
