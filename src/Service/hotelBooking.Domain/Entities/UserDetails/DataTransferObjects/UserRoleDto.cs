namespace hotelBooking.Domain.Entities.UserDetails.DataTransferObjects
{
    public class UserRoleDto
    {
        public string? RoleId { get; set; }
        public string? RoleName { get; set; }
        public bool Enabled { get; set; }
    }
}
