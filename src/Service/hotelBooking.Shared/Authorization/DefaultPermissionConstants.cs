using System.Collections.ObjectModel;

namespace hotelBooking.Shared.Authorization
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
        public const string PopularLandmark = nameof(PopularLandmark);
        public const string HotelContactPerson = nameof(HotelContactPerson);
        public const string HotelRoom = nameof(HotelRoom);
        public const string HotelRoomInventory = nameof(HotelRoomInventory);
        public const string HotelRate = nameof(HotelRate);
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
        public const string Package = nameof(Package);
    }

    public static class DefaultPermissions
    {
        private static readonly DefaultPermission[] _all = new DefaultPermission[]
        {
            new("View Roles", DefaultActions.View, DefaultResource.Roles),
            new("Create Roles", DefaultActions.Create, DefaultResource.Roles),
            new("Update Roles", DefaultActions.Update, DefaultResource.Roles),
            new("Delete Roles", DefaultActions.Delete, DefaultResource.Roles),

            new("View UserRoles", DefaultActions.View, DefaultResource.UserRoles),
            new("Update UserRoles", DefaultActions.Update, DefaultResource.UserRoles),

            new("View Master Data", DefaultActions.View, DefaultResource.Master),
            new("Create Master Data", DefaultActions.Create, DefaultResource.Master),
            new("Update Master Data", DefaultActions.Update, DefaultResource.Master),
            new("Delete Master Data", DefaultActions.Delete, DefaultResource.Master),

            new("View Hotel Data", DefaultActions.View, DefaultResource.Hotel, IsHotel : true),
            new("Create Hotel Data", DefaultActions.Create, DefaultResource.Hotel, IsHotel : true),
            new("Update Hotel Data", DefaultActions.Update, DefaultResource.Hotel, IsHotel : true),
            new("Delete Hotel Data", DefaultActions.Delete, DefaultResource.Hotel, IsHotel : true),
            
            new("View Popular Landmark", DefaultActions.View, DefaultResource.Hotel, IsHotel : true),
            new("Create Popular Landmark", DefaultActions.Create, DefaultResource.Hotel, IsHotel : true),
            new("Update Popular Landmark", DefaultActions.Update, DefaultResource.Hotel, IsHotel : true),
            //new("Delete Hotel Data", DefaultActions.Delete, DefaultResource.Hotel, IsHotel : true),

            new("View HotelConfiguration Data", DefaultActions.View, DefaultResource.HotelConfiguration, IsHotel : true),
            new("Update HotelConfiguration Data", DefaultActions.Update, DefaultResource.HotelConfiguration, IsHotel : true),

            new("View HotelContactPerson Data", DefaultActions.View, DefaultResource.HotelContactPerson,   IsHotel : true),
            new("Create HotelContactPerson Data", DefaultActions.Create, DefaultResource.HotelContactPerson, IsHotel : true),
            new("Update HotelContactPerson Data", DefaultActions.Update, DefaultResource.HotelContactPerson, IsHotel : true),
            new("Delete HotelContactPerson Data", DefaultActions.Delete, DefaultResource.HotelContactPerson, IsHotel : true),

            new("View", DefaultActions.View, DefaultResource.PopularLandmark,   IsHotel : true),
            new("Create", DefaultActions.Create, DefaultResource.PopularLandmark, IsHotel : true),
            new("Update", DefaultActions.Update, DefaultResource.PopularLandmark, IsHotel : true),
            new("Delete", DefaultActions.Delete, DefaultResource.PopularLandmark, IsHotel : true),

            new("View HotelRoom Data", DefaultActions.View, DefaultResource.HotelRoom,     IsHotel : true),
            new("Create HotelRoom Data", DefaultActions.Create, DefaultResource.HotelRoom, IsHotel : true),
            new("Update HotelRoom Data", DefaultActions.Update, DefaultResource.HotelRoom, IsHotel : true),
            new("Delete HotelRoom Data", DefaultActions.Delete, DefaultResource.HotelRoom, IsHotel : true),

            new("View HotelRoomInventory Data", DefaultActions.View, DefaultResource.HotelRoomInventory,     IsHotel : true),
            new("Create HotelRoomInventory Data", DefaultActions.Create, DefaultResource.HotelRoomInventory, IsHotel : true),
            new("Update HotelRoomInventory Data", DefaultActions.Update, DefaultResource.HotelRoomInventory, IsHotel : true),
            new("Delete HotelRoomInventory Data", DefaultActions.Delete, DefaultResource.HotelRoomInventory, IsHotel : true),

            new("View HotelRate Data", DefaultActions.View, DefaultResource.HotelRate,     IsHotel : true),
            new("Create HotelRate Data", DefaultActions.Create, DefaultResource.HotelRate, IsHotel : true),
            new("Update HotelRate Data", DefaultActions.Update, DefaultResource.HotelRate, IsHotel : true),
            new("Delete HotelRate Data", DefaultActions.Delete, DefaultResource.HotelRate, IsHotel : true),

            new("Create RateParameter Data", DefaultActions.Create, DefaultResource.RateParameter, IsHotel : true),
            new("Update RateParameter Data", DefaultActions.Update, DefaultResource.RateParameter, IsHotel : true),

            new("View RateAllotment Data", DefaultActions.View, DefaultResource.RateAllotment,     IsHotel : true),
            new("Create RateAllotment Data", DefaultActions.Create, DefaultResource.RateAllotment, IsHotel : true),
            new("Update RateAllotment Data", DefaultActions.Update, DefaultResource.RateAllotment, IsHotel : true),
            new("Delete RateAllotment Data", DefaultActions.Delete, DefaultResource.RateAllotment, IsHotel : true),

            new("View RateCancellation Data", DefaultActions.View, DefaultResource.RateCancellation,     IsHotel : true),
            new("Create RateCancellation Data", DefaultActions.Create, DefaultResource.RateCancellation, IsHotel : true),
            new("Update RateCancellation Data", DefaultActions.Update, DefaultResource.RateCancellation, IsHotel : true),
            new("Delete RateCancellation Data", DefaultActions.Delete, DefaultResource.RateCancellation, IsHotel : true),

            new("View RateSurCharge Data", DefaultActions.View, DefaultResource.RateSurCharge,     IsHotel : true),
            new("Create RateSurCharge Data", DefaultActions.Create, DefaultResource.RateSurCharge, IsHotel : true),
            new("Update RateSurCharge Data", DefaultActions.Update, DefaultResource.RateSurCharge, IsHotel : true),
            new("Delete RateSurCharge Data", DefaultActions.Delete, DefaultResource.RateSurCharge, IsHotel : true),
            
            new("View RateMarketRestriction Data", DefaultActions.View, DefaultResource.RateMarketRestriction,     IsHotel : true),
            new("Update RateMarketRestriction Data", DefaultActions.Update, DefaultResource.RateMarketRestriction, IsHotel : true),

            new("View RateRestriction Data", DefaultActions.View, DefaultResource.RateRestriction,     IsHotel : true),
            new("Create RateRestriction Data", DefaultActions.Create, DefaultResource.RateRestriction, IsHotel : true),
            new("Update RateRestriction Data", DefaultActions.Update, DefaultResource.RateRestriction, IsHotel : true),
            new("Delete RateRestriction Data", DefaultActions.Delete, DefaultResource.RateRestriction, IsHotel : true),

            new("View Summary Data", DefaultActions.View, DefaultResource.Summary,     IsHotel : true),

            new("View CountryGroup Data", DefaultActions.View, DefaultResource.CountryGroup,     IsHotel : true),
            new("Create CountryGroup Data", DefaultActions.Create, DefaultResource.CountryGroup, IsHotel : true),
            new("Update CountryGroup Data", DefaultActions.Update, DefaultResource.CountryGroup, IsHotel : true),
            new("Delete CountryGroup Data", DefaultActions.Delete, DefaultResource.CountryGroup, IsHotel : true),

            new("View HotelPhotos Data", DefaultActions.View, DefaultResource.HotelPhotos, IsHotel : true),
            new("Update HotelPhotos Data", DefaultActions.Update, DefaultResource.HotelPhotos, IsHotel : true),
            new("Delete HotelPhotos Data", DefaultActions.Delete, DefaultResource.HotelPhotos, IsHotel : true),


            new("View User Data", DefaultActions.View, DefaultResource.User,     IsHotel : true),
            new("Create User Data", DefaultActions.Create, DefaultResource.User, IsHotel : true),
            new("Update User Data", DefaultActions.Update, DefaultResource.User, IsHotel : true),
            new("Delete User Data", DefaultActions.Delete, DefaultResource.User, IsHotel : true),

            new("Update ChangePassword Data", DefaultActions.Update, DefaultResource.ChangePassword, IsHotel : true),

            new("View AssignHotel Data", DefaultActions.View, DefaultResource.AssignHotel, IsHotel : true),
            new("Update AssignHotel Data", DefaultActions.Update, DefaultResource.AssignHotel, IsHotel : true),

            new("View AssignRole Data", DefaultActions.View, DefaultResource.AssignRole, IsHotel : true),
            new("Update AssignRole Data", DefaultActions.Update, DefaultResource.AssignRole, IsHotel : true),

            new("Update LockedUser Data", DefaultActions.Update, DefaultResource.LockedUser, IsHotel : true),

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
            
            new("View", DefaultActions.View, DefaultResource.Package),
            new("Create", DefaultActions.Create, DefaultResource.Package),
            new("Update", DefaultActions.Update, DefaultResource.Package),
            new("Delete", DefaultActions.Delete, DefaultResource.Package),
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
