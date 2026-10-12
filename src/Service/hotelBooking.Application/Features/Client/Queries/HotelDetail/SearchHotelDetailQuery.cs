using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common.Client;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Client.Queries.HotelDetail
{
    public class SearchHotelDetailQuery : IRequest<ResponseModel<HotelDetailSearchDto>>
    {
        public DateOnly CheckInDate { get; set; }
        public DateOnly CheckOutDate { get; set; }
        public int Room { get; set; }
        public List<ChildAdultListModel> PAX { get; set; } = new();

        public Guid HotelId { get; set; }
        public string? Origin { get; set; }
        public string? TpHotelId { get; set; } = string.Empty;
        public bool ThirdParty { get; set; }= false;
    }
}
