using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities
{
    [Table("UserDetail",Schema ="Users")]
    public class UserDetail :EntityBase
    {
        public string AspNetUserId { get; set; } = null!;

        public string? FirstName { get; set; }

        public string? MiddleName { get; set; }

        public string? LastName { get; set; }

        public string UserName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public DateTime? LastLoginDate { get; set; }

        public DateTime? LastPasswordResetDate { get; set; }

        public TimeSpan? StartAt { get; set; }

        public TimeSpan? EndAt { get; set; } 
        public int InvalidAttempts { get; set; }
        public bool IsLocked { get; set; } = false;
        public int Status { get; set; }
        public bool IsDeleted { get; set; } = false;
        public decimal LoyaltyPoint { get; set; }
    }
}
