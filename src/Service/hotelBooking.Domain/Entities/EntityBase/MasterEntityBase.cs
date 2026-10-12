using System.ComponentModel.DataAnnotations;

namespace hotelBooking.Domain.Entities
{
    public class MasterEntityBase : EntityBase
    {
        [MaxLength(50)]
        public required string Name { get; set; }
        public string? Description { get; set; }
    }
}
