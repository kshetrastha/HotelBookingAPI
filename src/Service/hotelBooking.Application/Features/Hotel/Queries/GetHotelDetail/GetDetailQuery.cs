using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelDetail
{
    public class GetDetailQuery : IRequest<ResponseModel<DetailHotelModel>>
    {
        public required Guid Id { get; set; }
    }
}
