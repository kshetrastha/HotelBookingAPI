using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.CreatePopularLandmark
{
    public class CreatePopularLandmarkCommand : IRequest<ResponseModel<string>>
    {
        public int Type { get; set; }
        public string Name { get; set; }
        public double Distance { get; set; } //---> always in KM
        public Guid HotelDetailId { get; set; }
    }
}
