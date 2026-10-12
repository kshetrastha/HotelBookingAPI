using Application.Enum;

namespace Application.Models.Account
{
    public class TokenResponse
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public DateTime RefreshTokenExpiryTime { get; set; }
        public DateTime TokenExpiryTime { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public bool IsSuperAdmin { get; set; }
        public UserType UserType { get; set; }
        public string Roles { get; set; }
        public List<string> Permissions { get; set; }
        public List<string> Hotels { get; set; }
        public bool IsShowAdminSidebar { get; set; }
        public bool IsFrontDesk { get; set; }
    }
}
