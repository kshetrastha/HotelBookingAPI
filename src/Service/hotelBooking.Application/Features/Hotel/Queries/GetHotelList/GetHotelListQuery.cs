using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelList
{
    public class GetHotelListQuery : PaginationModel,IRequest<ResponseModel<HotelPaginationModel>>
    {
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
        public bool IsParent { get; set; } = false;
    }
}
