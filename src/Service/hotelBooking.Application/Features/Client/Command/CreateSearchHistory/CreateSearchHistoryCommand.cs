using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Client.Command.CreateSearchHistory
{
    public class CreateSearchHistoryCommand : IRequest<ResponseModel<string>>
    {
        public string Keyword { get; set; }
        public Guid? HotelId { get; set; }
        public DateOnly CheckInDate { get; set; }
        public DateOnly CheckOutDate { get; set; }
        public int Room { get; set; }
        public int Adult { get; set; }
        public int Child { get; set; }
    }
}
