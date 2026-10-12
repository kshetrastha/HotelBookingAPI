using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common.Client;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Client.Queries.GetSearchHotel
{
    public class HotelSearchQuery : IRequest<ResponseModel<SearchHotelPaginatedDto>>
    {
        public DateOnly CheckInDate { get; set; }
        public DateOnly CheckOutDate { get; set; }
        public int Room { get; set; }
        public List<ChildAdultListModel> PAX { get; set; } = new();

        public string? City { get; set; }
        public int PageNum { get; set; } = 1;
        public string? Origin { get; set; }
        public string? OrderBy { get; set; }
        public bool IsAsc { get; set; } = true;
        public int? Nationality { get; set; }
        public bool ATCExhausted { get; set; }
        public bool ChariotExhausted { get; set; }
        public bool TravelPrologueExhausted { get; set; }
        public int ATCCount { get; set; }
        public int ChariotCount { get; set; }
        public int TravelAffiliateCount { get; set; }
        public string? RequestId { get; set; }
        public bool ATCStarted { get; set; } = false;
        public bool ChariotStarted { get; set; } = false;
        public bool TPStarted { get; set; } = false;

    }
}
