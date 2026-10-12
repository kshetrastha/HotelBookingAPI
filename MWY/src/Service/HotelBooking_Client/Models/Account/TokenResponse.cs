using HotelBooking_Client.Enum;

namespace HotelBooking_Client.Models.Account
{
    public class TokenResponse
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public DateTime RefreshTokenExpiryTime { get; set; }
        public DateTime TokenExpiryTime { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public UserType UserType { get; set; }
        public decimal LoyaltyPoint { get; set; }
    }
}
