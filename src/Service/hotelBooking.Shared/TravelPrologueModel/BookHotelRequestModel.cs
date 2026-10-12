using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Shared.TravelPrologueModel
{
    public class BookHotelRequestModel
    {
        public string  Token { get; set; } = string.Empty;
        public string BookingSource { get; set; } = string.Empty;
        public List<Traveller> Travellers { get; set; } = new List<Traveller>();
        public BillingAddressDetail BillingAddressDetails { get; set; } = new BillingAddressDetail();
        public PaymentDetail? PaymentDetails { get; set; }
    }
    public class Traveller
    {
        public int Index { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string CountryCode { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string TravellerType { get; set; } = string.Empty;
        public string Salutation { get; set; } = string.Empty;
        public string Nationality { get; set; } = string.Empty;
        public string InRoomNo { get; set; } = string.Empty;
    }
    public class BillingAddressDetail
    {
        public string BillingLine1 { get; set; } = string.Empty;
        public string BillingLine2 { get; set; } = string.Empty;
        public string BillingCity { get; set; } = string.Empty;
        public string BillingState { get; set; } = string.Empty;
        public string BillingCountry { get; set; } = string.Empty;
        public string BillingZipCode { get; set; } = string.Empty;
    }
    public class PaymentDetail
    {

    }
}
