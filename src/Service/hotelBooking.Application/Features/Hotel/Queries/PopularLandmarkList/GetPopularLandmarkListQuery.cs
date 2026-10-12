using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.PopularLandmarkList
{
    public class GetPopularLandmarkListQuery : IRequest<ResponseModel<List<PopularLandmarkDto>>>
    {
        public Guid HotelId { get; set; }
    }
}
