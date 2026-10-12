namespace hotelBooking.Domain.Entities.Settings.DataTransferObject
{
    public class TenantDto
    {
        public Guid Id { get; set; }
        public string Key { get; set; } = null!;
        public bool IsActive { get; set; }
        public string Name { get; set; } = null!;
    }
}
