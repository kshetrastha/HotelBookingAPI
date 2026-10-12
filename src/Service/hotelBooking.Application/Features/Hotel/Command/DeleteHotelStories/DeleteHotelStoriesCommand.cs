using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.DeleteHotelStories
{
    public class DeleteHotelStoriesCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
    }
}
