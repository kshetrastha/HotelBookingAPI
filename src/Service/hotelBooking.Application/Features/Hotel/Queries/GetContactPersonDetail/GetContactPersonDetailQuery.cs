using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetContactPersonDetail
{
    public class GetContactPersonDetailQuery : IRequest<ResponseModel<HotelContactPersonDetail>> 
    {
        public required Guid ContactPersonId { get; set; }
    }
}
