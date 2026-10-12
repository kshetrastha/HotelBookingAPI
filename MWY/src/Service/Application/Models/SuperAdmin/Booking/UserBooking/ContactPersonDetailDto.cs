namespace Application.Models.SuperAdmin.Booking.UserBooking
{
    public class ContactPersonDetailDto
    {
        public Guid? UserId { get; set; }
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public string AddressLine1 { get; set; } = default!;
        public string? AddressLine2 { get; set; }
        public string State { get; set; } = default!;
        public string ZipCode { get; set; } = default!;
        public string? SpecialRequests { get; set; }
    }
}