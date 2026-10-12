using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.DeleteHotelFile
{
    public class DeleteHotelFileCommand : IRequest<ResponseModel<string>>
    {
        public List<Guid> Id { get; set; }
    }
}
