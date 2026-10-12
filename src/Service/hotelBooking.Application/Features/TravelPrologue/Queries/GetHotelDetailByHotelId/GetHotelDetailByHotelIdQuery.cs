using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.TravelPrologue.Queries.GetHotelList;
using hotelBooking.Shared.TravelPrologueModel;
using MediatR;

namespace hotelBooking.Application.Features.TravelPrologue.Queries.GetHotelDetailByHotelId
{
    public class GetHotelDetailByHotelIdQuery : IRequest<ResponseModel<TravelPrologueHotelDetailData>>
    {
        public DateOnly CheckInDate { get; set; }
        public DateOnly CheckOutDate { get; set; }
        public List<SearchPAXModel> PAX { get; set; }
        public string HotelId { get; set; }
        public string? PassportIssuanceCountry { get; set; } 
    }
}
