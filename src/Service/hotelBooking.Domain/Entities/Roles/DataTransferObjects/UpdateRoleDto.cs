using System.ComponentModel.DataAnnotations;

namespace hotelBooking.Domain.Entities.Roles.DataTransferObjects
{
    public class UpdateRoleDto
    {
        [Required]
        public string NewRole { get; set; }

        [Required]
        public string OldRole { get; set; }
    }
}
