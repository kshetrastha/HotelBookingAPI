using hotelBooking.Domain.Entities.ExternalHotelSurcharges.DatabaseModel;
using hotelBooking.Shared.TravelPrologueModel;

namespace hotelBooking.Domain.Entities.Client.DataTransferObjects
{
    public class HotelDetailSearchDto
    {
        public Guid Id { get; set; }
        public string HotelName { get; set; }
        public string Currency { get; set; } = "MYR";

        public string Description { get; set; }
        public int Star { get; set; }
        public int EstablishedYear { get; set; }
        public string ImportantNotes { get; set; }
        public string HotelStrength { get; set; }
        public string PropertyType { get; set; }
        public string CountryName { get; set; }
        public string CityName { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string Website { get; set; }
        public string Zip { get; set; }
        public string StateName { get; set; }
        public string Alpha2Code { get; set; }
        public string FileURL { get; set; }
        public string TotalImage { get; set; }
        public List<BeddingRoomTypeSearchDto> BeddingList { get; set; }
        public List<ImageSearchDto> ImageList { get; set; }
        public List<FacilitiesSearchDto> Amenities { get; set; }
        public List<FacilitiesSearchDto> Facilities { get; set; }
        public List<LandmarkSearchDto> PopularLandmarks { get; set; }
        public List<TravelPrologueRoomGroup> LstRooms { get; set; } = new();
        // Travel Affiliate: set when the live availability call returned no rooms (hotel content then comes from the synced tables)
        public string? AvailabilityMessage { get; set; }
        public List<ExternalHotelSurcharge> ExternalSurcharges { get; set; } = new();
    }
}
