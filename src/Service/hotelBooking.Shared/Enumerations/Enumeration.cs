using System.ComponentModel;

namespace hotelBooking.Shared.Enumerations
{
    public enum Status
    {
        Active = 1,
        Inactive,
        Blocked,
        Unauthorized
    }

    public enum Days
    {
        Sunday = 1,
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday,
    }

    public enum UserType
    {
        Admin = 1,
        Hotel,
        Client
    }

    public enum TransactionType
    {
        [Description("Deposit")]
        Deposit = 1,
        [Description("Payment")]
        Payment
    }

    public enum TransactionForEnum
    {
        [Description("Hotel Booking")]
        HotelBooking = 1,
        [Description("Package")]
        Package = 2,
        [Description("Transfer")]
        Transfer,
        [Description("Travel Affiliates")]
        TravelAffiliates
    }

    public enum PaymentGateway
    {
        [Description("SenangPay")]
        SenangPay = 1,
        [Description("Loyalty Point")]
        Loyalty,
        [Description("Walk In")]
        WalkIn,
        [Description("Cregis")]
        Cregis
    }

    public enum DiscountTypeEnum
    {
        Percentage = 1,
        Fixed
    }
    public enum BookingEndPoint
    {
        PrologueAPI = 1,  
        Internal = 999

    }
   
    public enum TravelPrologueRoomCategory
    {
        Superior = 1,
        Deluxe,
        Premium,
    }
    public enum AppClient
    {
        Admin = 1,
        FrontDeskPMS = 2,
        MWY = 3,
        ATC = 4
    }
}
