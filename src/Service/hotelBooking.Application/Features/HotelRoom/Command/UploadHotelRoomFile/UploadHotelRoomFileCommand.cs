using hotelBooking.Application.Common.Model;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace hotelBooking.Application.Features.HotelRoom.Command.UploadHotelRoomFile
{
    public class UploadHotelRoomFileCommand : IRequest<ResponseModel<string>>
    {
        public required Guid HotelRoomTypeId { get; set; }
        public required Guid HotelId { get; set; }
        public required Guid FileTypeId { get; set; }
        public List<IFormFile> Files { get; set; }
    }
}
