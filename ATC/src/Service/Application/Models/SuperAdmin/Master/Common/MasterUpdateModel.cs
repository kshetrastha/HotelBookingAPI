using System.ComponentModel.DataAnnotations;

namespace Application.Models.SuperAdmin.Master.Common
{
    public class MasterUpdateModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Name required.")]
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }
}
