namespace hotelBooking.Shared.settings
{
    public class JobSchedulesDto
    {
        public Guid Id { get; set; }
        public string JobName { get; set; }
        public string JobKey { get; set; }
        public string CronExpression { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }
}
