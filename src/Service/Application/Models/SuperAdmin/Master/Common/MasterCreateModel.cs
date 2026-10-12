using System.ComponentModel.DataAnnotations;

namespace Application.Models.SuperAdmin.Master.Common
{
    public class MasterCreateModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Name required.")]
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
    }
}
