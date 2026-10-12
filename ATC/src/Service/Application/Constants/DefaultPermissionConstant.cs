using System.Collections.ObjectModel;
using System.Data;

namespace Application.Constants
{
    public static class DefaultActions
    {
        public const string View = nameof(View);
        public const string Create = nameof(Create);
        public const string Update = nameof(Update);
        public const string Delete = nameof(Delete);
    }

    public static class DefaultResource
    {
        public const string Roles = nameof(Roles);
        public const string UserRoles = nameof(UserRoles);
        public const string Master = nameof(Master);
        public const string Hotel = nameof(Hotel);
        public const string HotelConfiguration = nameof(HotelConfiguration);
        public const string HotelContactPerson = nameof(HotelContactPerson);
        public const string PopularLandmark = nameof(PopularLandmark);
        public const string HotelRoom = nameof(HotelRoom);
        public const string HotelRoomInventory = nameof(HotelRoomInventory);
        public const string HotelRate = nameof(HotelRate);
        public const string SelfBooking = nameof(SelfBooking);
        public const string RateParameter = nameof(RateParameter);
        public const string RateAllotment = nameof(RateAllotment);
        public const string RateCancellation = nameof(RateCancellation);
        public const string RateSurCharge = nameof(RateSurCharge);
        public const string RateMarketRestriction = nameof(RateMarketRestriction);
        public const string RateRestriction = nameof(RateRestriction);
        public const string Summary = nameof(Summary);
        public const string CountryGroup = nameof(CountryGroup);
        public const string HotelPhotos = nameof(HotelPhotos);
        public const string User = nameof(User);
        public const string ChangePassword = nameof(ChangePassword);
        public const string AssignHotel = nameof(AssignHotel);
        public const string AssignRole = nameof(AssignRole);
        public const string LockedUser = nameof(LockedUser);
        public const string HotelTransaction = nameof(HotelTransaction);
        public const string UserTransaction = nameof(UserTransaction);
        public const string TourGuide = nameof(TourGuide);
        public const string DynamicPage = nameof(DynamicPage);
        public const string PopDestination = nameof(PopDestination);
        public const string Blog = nameof(Blog);
        private static readonly Dictionary<string, string> Descriptions = new Dictionary<string, string>
        {
         { Roles, "Roles" },
         { UserRoles, "User Roles" },
         { Master, "Master" },
         { Hotel, "Hotel" },
         { HotelConfiguration, "Hotel Configuration" },
         { HotelContactPerson, "Hotel Contact person" },
         { PopularLandmark, "Popular Landmark" },
         { HotelRoom, "Hotel Room" },
         { HotelRoomInventory, "Hotel Room Inventory" },
         { HotelRate, "Hotel Rate" },
         { SelfBooking, "Self Booking" },
         { RateParameter, "Rate Parameter" },
         { RateAllotment, "Rate Allotment" },
         { RateCancellation, "Rate Cancellation" },
         { RateSurCharge, "Rate SurCharge" },
         { RateMarketRestriction, "Rate Market Restriction" },
         { RateRestriction, "Rate Restriction" },
         { Summary, "Summary" },
         { CountryGroup, "Country Group" },
         { HotelPhotos, "Hotel Photos" },
         { User, "User" },
         { ChangePassword, "Change Password" },
         { AssignHotel, "Assign Hotel" },
         { AssignRole, "Assign Role" },
         { LockedUser, "Locked User" },
         { HotelTransaction, "Hotel Transaction" },
         { UserTransaction, "User Transaction" },
         { TourGuide, "Tour & Guide" },
         { DynamicPage, "Dynamic Pages" },
         { PopDestination, "Popular Destination" },
         { Blog, "Blog" }
        };
        public static string GetDescription(string resourceName)
        {
            if (Descriptions.TryGetValue(resourceName, out var description))
            {
                return description;
            }
            else
            {
                return null;
            }
        }

    }

    public static class DefaultPermissions
    {
        private static readonly DefaultPermission[] _all = new DefaultPermission[]
        {
            new("View", DefaultActions.View, DefaultResource.Roles),
            new("Create", DefaultActions.Create, DefaultResource.Roles),
            new("Update", DefaultActions.Update, DefaultResource.Roles),
            new("Delete", DefaultActions.Delete, DefaultResource.Roles),

            new("View", DefaultActions.View, DefaultResource.UserRoles),
            new("Update", DefaultActions.Update, DefaultResource.UserRoles),

            new("View", DefaultActions.View, DefaultResource.Master),
            new("Create", DefaultActions.Create, DefaultResource.Master),
            new("Update", DefaultActions.Update, DefaultResource.Master),
            new("Delete", DefaultActions.Delete, DefaultResource.Master),

            new("View", DefaultActions.View, DefaultResource.Hotel, IsHotel : true),
            new("Create", DefaultActions.Create, DefaultResource.Hotel, IsHotel : true),
            new("Update", DefaultActions.Update, DefaultResource.Hotel, IsHotel : true),
            new("Delete", DefaultActions.Delete, DefaultResource.Hotel, IsHotel : true),

            new("View", DefaultActions.View, DefaultResource.HotelConfiguration, IsHotel : true),
            new("Update", DefaultActions.Update, DefaultResource.HotelConfiguration, IsHotel : true),

            new("View", DefaultActions.View, DefaultResource.HotelContactPerson,   IsHotel : true),
            new("Create", DefaultActions.Create, DefaultResource.HotelContactPerson, IsHotel : true),
            new("Update", DefaultActions.Update, DefaultResource.HotelContactPerson, IsHotel : true),
            new("Delete", DefaultActions.Delete, DefaultResource.HotelContactPerson, IsHotel : true),

            new("View", DefaultActions.View, DefaultResource.PopularLandmark,   IsHotel : true),
            new("Create", DefaultActions.Create, DefaultResource.PopularLandmark , IsHotel : true),
            new("Update", DefaultActions.Update, DefaultResource.PopularLandmark, IsHotel : true),
            new("Delete", DefaultActions.Delete, DefaultResource.PopularLandmark, IsHotel : true),

            new("View", DefaultActions.View, DefaultResource.HotelRoom,     IsHotel : true),
            new("Create", DefaultActions.Create, DefaultResource.HotelRoom, IsHotel : true),
            new("Update", DefaultActions.Update, DefaultResource.HotelRoom, IsHotel : true),
            new("Delete", DefaultActions.Delete, DefaultResource.HotelRoom, IsHotel : true),

            new("View", DefaultActions.View, DefaultResource.HotelRoomInventory,     IsHotel : true),
            new("Create", DefaultActions.Create, DefaultResource.HotelRoomInventory, IsHotel : true),
            new("Update", DefaultActions.Update, DefaultResource.HotelRoomInventory, IsHotel : true),
            new("Delete", DefaultActions.Delete, DefaultResource.HotelRoomInventory, IsHotel : true),

            new("View", DefaultActions.View, DefaultResource.HotelRate,     IsHotel : true),
            new("Create", DefaultActions.Create, DefaultResource.HotelRate, IsHotel : true),
            new("Update", DefaultActions.Update, DefaultResource.HotelRate, IsHotel : true),
            new("Delete", DefaultActions.Delete, DefaultResource.HotelRate, IsHotel : true),
            
            new("View", DefaultActions.View, DefaultResource.SelfBooking, IsHotel : true),
            new("Book", DefaultActions.Create, DefaultResource.SelfBooking, IsHotel : true),

            new("Create", DefaultActions.Create, DefaultResource.RateParameter, IsHotel : true),
            new("Update", DefaultActions.Update, DefaultResource.RateParameter, IsHotel : true),

            new("View", DefaultActions.View, DefaultResource.RateAllotment,     IsHotel : true),
            new("Create", DefaultActions.Create, DefaultResource.RateAllotment, IsHotel : true),
            new("Update", DefaultActions.Update, DefaultResource.RateAllotment, IsHotel : true),
            new("Delete", DefaultActions.Delete, DefaultResource.RateAllotment, IsHotel : true),

            new("View", DefaultActions.View, DefaultResource.RateCancellation,     IsHotel : true),
            new("Create", DefaultActions.Create, DefaultResource.RateCancellation, IsHotel : true),
            new("Update", DefaultActions.Update, DefaultResource.RateCancellation, IsHotel : true),
            new("Delete", DefaultActions.Delete, DefaultResource.RateCancellation, IsHotel : true),

            new("View", DefaultActions.View, DefaultResource.RateSurCharge,     IsHotel : true),
            new("Create", DefaultActions.Create, DefaultResource.RateSurCharge, IsHotel : true),
            new("Update", DefaultActions.Update, DefaultResource.RateSurCharge, IsHotel : true),
            new("Delete", DefaultActions.Delete, DefaultResource.RateSurCharge, IsHotel : true),

            new("View", DefaultActions.View, DefaultResource.RateMarketRestriction,     IsHotel : true),
            new("Update", DefaultActions.Update, DefaultResource.RateMarketRestriction, IsHotel : true),

            new("View", DefaultActions.View, DefaultResource.RateRestriction,     IsHotel : true),
            new("Create", DefaultActions.Create, DefaultResource.RateRestriction, IsHotel : true),
            new("Update", DefaultActions.Update, DefaultResource.RateRestriction, IsHotel : true),
            new("Delete", DefaultActions.Delete, DefaultResource.RateRestriction, IsHotel : true),

            new("View", DefaultActions.View, DefaultResource.Summary,     IsHotel : true),

            new("View", DefaultActions.View, DefaultResource.CountryGroup,     IsHotel : true),
            new("Create", DefaultActions.Create, DefaultResource.CountryGroup, IsHotel : true),
            new("Update", DefaultActions.Update, DefaultResource.CountryGroup, IsHotel : true),
            new("Delete", DefaultActions.Delete, DefaultResource.CountryGroup, IsHotel : true),

            new("View", DefaultActions.View, DefaultResource.HotelPhotos, IsHotel : true),
            new("Update", DefaultActions.Update, DefaultResource.HotelPhotos, IsHotel : true),
            new("Delete", DefaultActions.Delete, DefaultResource.HotelPhotos, IsHotel : true),


            new("View", DefaultActions.View, DefaultResource.User,     IsHotel : true),
            new("Create", DefaultActions.Create, DefaultResource.User, IsHotel : true),
            new("Update", DefaultActions.Update, DefaultResource.User, IsHotel : true),
            new("Delete", DefaultActions.Delete, DefaultResource.User, IsHotel : true),

            new("Update", DefaultActions.Update, DefaultResource.ChangePassword, IsHotel : true),

            new("View", DefaultActions.View, DefaultResource.AssignHotel, IsHotel : true),
            new("Update", DefaultActions.Update, DefaultResource.AssignHotel, IsHotel : true),

            new("View", DefaultActions.View, DefaultResource.AssignRole, IsHotel : true),
            new("Update", DefaultActions.Update, DefaultResource.AssignRole, IsHotel : true),

            new("Update", DefaultActions.Update, DefaultResource.LockedUser, IsHotel : true),

            new("View", DefaultActions.View, DefaultResource.HotelTransaction),

            new("View", DefaultActions.View, DefaultResource.UserTransaction),

            new("View", DefaultActions.View, DefaultResource.TourGuide),
            new("Create", DefaultActions.Create, DefaultResource.TourGuide),
            new("Update", DefaultActions.Update, DefaultResource.TourGuide),
            new("Delete", DefaultActions.Delete, DefaultResource.TourGuide),

            new("View", DefaultActions.View, DefaultResource.DynamicPage),
            new("Create", DefaultActions.Create, DefaultResource.DynamicPage),
            new("Update", DefaultActions.Update, DefaultResource.DynamicPage),
            new("Delete", DefaultActions.Delete, DefaultResource.DynamicPage),

            new("View", DefaultActions.View, DefaultResource.PopDestination),
            new("Create", DefaultActions.Create, DefaultResource.PopDestination),
            new("Update", DefaultActions.Update, DefaultResource.PopDestination),
            new("Delete", DefaultActions.Delete, DefaultResource.PopDestination),
            
            new("View", DefaultActions.View, DefaultResource.Blog),
            new("Create", DefaultActions.Create, DefaultResource.Blog),
            new("Update", DefaultActions.Update, DefaultResource.Blog),
            new("Delete", DefaultActions.Delete, DefaultResource.Blog),
        };

        public static IReadOnlyList<DefaultPermission> All { get; } = new ReadOnlyCollection<DefaultPermission>(_all);
        public static IReadOnlyList<DefaultPermission> Hotel { get; } = new ReadOnlyCollection<DefaultPermission>(_all.Where(p => p.IsHotel).ToArray());
    }

    public record DefaultPermission(string Description, string Action, string Resource, bool IsHotel = false)
    {
        public string Name => NameFor(Action, Resource);

        public static string NameFor(string action, string resource) => $"Permissions.{resource}.{action}";
    }
}
