using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelBeddingTypeList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetHotelBeddingTypeList
{
    public class GetHotelBeddingTypeListQuery : PaginationModel, IRequest<ResponseModel<HotelBeddingTypePaginationDto>>
    {
        public string Keyword { get; set; }
        public Guid HotelId { get; set; }
    }
}
