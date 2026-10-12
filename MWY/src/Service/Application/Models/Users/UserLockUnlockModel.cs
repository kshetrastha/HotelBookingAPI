namespace Application.Models.Users
{
    public class UserLockUnlockModel
    {
        public  string AspNetUserId { get; set; }
        public bool IsLocked { get; set; } = false;
    }
}
