namespace BITE.Api.Dtos
{
    public class OpeningTimesDto
    {
        public int Id { get; set; }
        public int RestaurantId { get; set; }
        public DayOfWeek? DayOfWeek { get; set; }
        public DateOnly? Date { get; set; }
        public TimeOnly? Open { get; set; }
        public TimeOnly? Close { get; set; }
        public bool IsClosed { get; set; }
    }
}