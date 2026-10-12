using Microsoft.AspNetCore.Identity;

namespace hotelBooking.Application.Models.Users;
public class ApplicationRole : IdentityRole
{
    public string? Description { get; set; }
    public bool IsShowAdminSidebar { get; set; }
    public bool IsFrontDesk { get; set; }
    public bool IsHotelUser { get; set; }

    public ApplicationRole(string name, string? description = null, bool isShowAdminSidebar = false, bool isHotelUser = false, bool isFrontDesk = false)
        : base(name)
    {
        IsShowAdminSidebar = isShowAdminSidebar;
        IsHotelUser = isHotelUser;
        IsFrontDesk = isFrontDesk;
        Description = description;
        NormalizedName = name.ToUpperInvariant();
    }
}

