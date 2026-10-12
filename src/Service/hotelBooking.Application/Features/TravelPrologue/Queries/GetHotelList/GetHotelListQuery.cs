using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common.Client;
using hotelBooking.Shared.TravelPrologueModel;
using MediatR;

namespace hotelBooking.Application.Features.TravelPrologue.Queries.GetHotelList
{
    public class GetTPHotelListQuery : IRequest<ResponseModel<SearchTpHotelListDetailsResponse>>
    {
        public int City { get; set; }
        public string? Nationality { get; set; }
        public string DateRange { get; set; }
        public DateOnly CheckInDate { get; set; }
        public DateOnly CheckOutDate { get; set; }
        public List<SearchPAXModel> PAX { get; set; }

        public string[]? HotelIds { get; set; }
        public string? RequestId { get; set; }
        public bool IsChariot { get; set; }
        public string? CityName { get; set; }
        public string? CountryName { get; set; }

    }
    public class SearchPAXModel
    {
        public int RoomNumber { get; set; }
        public int Adult { get; set; } = 2;
        public int Child { get; set; } = 0;
        public List<ChildAgeModel> ChildAges { get; set; } = new();

    }


}
