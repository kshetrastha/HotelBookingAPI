using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetAllBedding
{
    public class GetAllBeddingQuery : IRequest<ResponseModel<List<HotelBeddingTypeDto>>>
    {
        public Guid HotelId { get; set; }
        public Guid? RoomTypeId { get; set; }
    }
}
