using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Tenant.DatabaseEntity
{
    [Index(nameof(Key), IsUnique = true)]
    [Table("Tenants", Schema = "Setting")]

    public class Tenants
    {
        public Guid Id { get; set; }
        public string Key { get; set; } = null!;
        public bool IsActive { get; set; }
        public string Name { get; set; } = null!;
    }
}
