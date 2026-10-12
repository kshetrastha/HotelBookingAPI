using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.UserDetails.DatabaseModel
{
    [Table("ApplicationRefreshToken", Schema = "Users")]
    public partial class ApplicationRefreshToken
    {
        [Key]
        public string Token { get; set; } = null!;

        public string UserId { get; set; } = null!;

        public string? Jwtid { get; set; }

        public string? RefreshToken { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime ExpireDate { get; set; }

        public bool Used { get; set; }

        public bool Invalidated { get; set; }
    }
}
