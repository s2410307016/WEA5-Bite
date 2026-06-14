namespace BITE.Api.Dtos
{
    public class OrderItemDto
    {
        public int Id { get; set; }
        public required int MenuItemId { get; set; }
        public required int Quantity { get; set; }
        public required decimal Price { get; set; }
    }

}
