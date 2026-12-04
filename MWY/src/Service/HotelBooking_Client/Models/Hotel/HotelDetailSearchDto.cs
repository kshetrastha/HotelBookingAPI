using HotelBooking_Client.Enum;
using HotelBooking_Client.Models.PrologueAPI;
using HotelBooking_Client.ServiceExtension.DataTypeExtension;

namespace HotelBooking_Client.Models.Hotel
{
    public class HotelDetailSearchDto : BasicHotelSearchModel
    {
        public Guid Id { get; set; }
        public string HotelName { get; set; }
        public string Description { get; set; }
        public string Currency { get; set; } = "MYR";
        public int Star { get; set; }
        public int EstablishedYear { get; set; }
        public string Website { get; set; }
        public string ImportantNotes { get; set; }
        public string? HotelStrength { get; set; }
        public string? PropertyType { get; set; }
        public string CountryName { get; set; }
        public string CityName { get; set; }
        public string AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string Zip { get; set; }
        public string StateName { get; set; }
        public string Alpha2Code { get; set; }
        public string FileURL { get; set; }
        public string TotalImage { get; set; }
        public string Source { get; set; } = string.Empty;
        public List<SearchPAXModel> PAX { get; set; }

        public List<BeddingRoomTypeSearchModel> BeddingList { get; set; }
        public List<ImageSearchModel> ImageList { get; set; }
        public List<FacilitiesSearchModel> Amenities { get; set; }
        public List<FacilitiesSearchModel> Facilities { get; set; }
        public List<PopularLandmarkSearchModel> PopularLandmarks { get; set; }
        public List<TravelPrologueRoomGroup> LstRooms { get; set; } = new();
        // Travel Affiliate: set when the live availability check returned no rooms
        public string? AvailabilityMessage { get; set; }
        public List<ExternalHotelSurcharge> ExternalSurcharges { get; set; }

    }
}
