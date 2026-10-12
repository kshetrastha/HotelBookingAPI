using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelFileList
{
    public class GetHotelFileListQuery : IRequest<ResponseModel<List<HotelFileDto>>>
    {
        public Guid HotelDetailId { get; set; }
        public Guid PhotoCategoryId { get; set; }
        public string? Origin { get; set; }
    }
}
