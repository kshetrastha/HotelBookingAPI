using System.ComponentModel;

namespace HotelBooking_Client.Enum
{
    public enum UserType
    {
        Admin = 1,
        Hotel,
        Client
    }
    public enum LandmarkEnum
    {
        [Description("Popular landmark")]
        PopularLandmark = 1,
        [Description("What's nearby")]
        Nearby,
        [Description("Closest Airport")]
        ClosestAirport,
        [Description("Restaurants and cafes")]
        Restaurants,
        [Description("Top Attraction")]
        TopAttraction,
        [Description("Public Transportation")]
        PublicTransportation,
        [Description("Hospital or Clinic")]
        HospitalClinic,
        [Description("Convenience store")]
        Convenience,
        [Description("Shopping")]
        Shopping
    }
}
