using System.ComponentModel.DataAnnotations;

namespace hotelBooking.Domain.Entities.Roles.DataTransferObjects
{
    public class RoleDtos
    {
        public string RoleId { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
    public class RoleViewDto
    {
        [Required]
        public string Role { get; set; }
    }
    public class UpdateRoleViewModel
    {
        [Required]
        public string NewRole { get; set; }

        [Required]
        public string OldRole { get; set; }
    }
}
