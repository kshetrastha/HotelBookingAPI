using hotelBooking.Domain.Entities.ExternalHotelSurcharges.DatabaseModel;

namespace hotelBooking.Domain.Entities.Client.DataTransferObjects
{
    public class SearchHotelPaginatedDto
    {
        public int TotalRow { get; set; }
        public List<SearchDetailDto> DataList { get; set; }
        public List<ExternalHotelSurcharge> ExternalSurcharges { get; set; }
        public bool ATCExhausted { get; set; }
        public bool ChariotExhausted { get; set; }
        public bool TravelPrologueExhausted { get; set; }
        public int ATCCount { get; set; }
        public int ChariotCount { get; set; }
        public int TravelAffiliateCount { get; set; }
        public string? RequestId { get; set; }

    }
}
