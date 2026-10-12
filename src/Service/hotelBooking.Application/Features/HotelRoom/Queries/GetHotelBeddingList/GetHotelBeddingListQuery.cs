using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetHotelBeddingList
{
    public class GetHotelBeddingListQuery : IRequest<ResponseModel<List<HotelBeddingTypeDto>>>
    {
        public Guid HotelRoomTypeId { get; set; }
        public Guid HotelId { get; set; }
    }
}
