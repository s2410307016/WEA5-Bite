namespace BITE.Api.Dtos
{
    public class OpeningTimesForUpdateDto
    {
        public DayOfWeek? DayOfWeek { get; set; }
        public TimeOnly? Open { get; set; }
        public TimeOnly? Close { get; set; }
        public DateOnly? Date { get; set; }
        public bool IsClosed { get; set; }
    }
}
