using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.TravelPrologue.Command;
using hotelBooking.Application.Features.TravelPrologue.Queries.GetHotelList;
using hotelBooking.Application.Features.TravelPrologue.Queries.GetRoomRates;
using hotelBooking.Application.Models.TravelPrologue;
using hotelBooking.Domain.Entities.TravelPrologue;
using hotelBooking.Shared.TravelPrologueModel;

namespace hotelBooking.Application.Contracts.Infrastructure.TravelPrologue
{
    public interface ITravelPrologueService
    {
        Task<TravelPrologueCityResponse> GetCitiesAsync(string countryCode, string getCitiesEndpoint);
        Task<TravelPrologueHotelDetailData> GetHotelDetailByHotelIdAsync(string tpHotelID, string checkIn,
            string checkOut, int adults, int childs, int rooms, string passportIssuanceCountry, List<SearchPAXModel> PAX);
        Task<TPGetHotelListByCityResponse> GetHotelListByCity(TPGetHotelListByCityRequest request);
        Task<SearchTpHotelListDetailsResponse> SearchHotelDetailLists(GetTPHotelListQuery query);
        Task<GetRoomRatesQuery> GetRoomRates(GetRoomRatesQuery query);
        Task<ResponseModel<BookingResponse>> BookRoom(Guid BookingOrderId);
        Task<ResponseModel<BookingOrder>> BookOrder(BookHotelCommand command);
        Task<BookingDetailsResponse> GetBookingDetails(string bookingRef);
        Task<ResponseModel<string>> CancelOrder(Guid BookingOrderId);
        Task<CitiesResponse> GetCityList(string countryCode);
    }
}
