using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.DeleteHotelDetail
{
    public class DeleteHotelDetailCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
    }
}
