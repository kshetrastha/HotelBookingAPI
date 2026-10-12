using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common.Client;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using MediatR;

namespace hotelBooking.Application.Features.Client.Command.CreateBooking
{
    public class CreateBookingCommand : BasicHotelSearchModel, IRequest<ResponseModel<string>>
    {
        public List<ChildAdultListModel> PAX { get; set; } = new();
        public List<PAXUserDetailModel> PAXDetail { get; set; } = new();

        public LoyaltyDropdown UseLoyaltyPoint { get; set; } = LoyaltyDropdown.None;
        public double LoyaltyPoint { get; set; }

        public ContactPersonDetailDto ContactPerson { get; set; } = new();
        public string? Origin { get; set; } = default!;
        public List<SelectedHotelRoomDto> RoomList { get; set; } = [];
    }
}
