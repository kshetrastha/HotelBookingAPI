using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.UploadHotelFile
{
    public class UploadHotelFileCommand : IRequest<ResponseModel<string>>
    {
        public required Guid Id { get; set; }
        public required Guid FileTypeId { get; set; }
        public List<Guid> FileIds { get; set; }
    }
}
