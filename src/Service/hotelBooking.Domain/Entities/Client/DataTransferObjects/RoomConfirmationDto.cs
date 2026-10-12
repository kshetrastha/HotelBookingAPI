using hotelBooking.Domain.Common.Client;

namespace hotelBooking.Domain.Entities.Client.DataTransferObjects
{
    public class RoomConfirmationDto : BasicHotelSearchModel
    {
        public string? City { get; set; }
        public string DateRange { get; set; }
        public string? Origin { get; set; }
        public List<ChildAdultListModel> PAX { get; set; } = new();

        public List<SelectedHotelRoomDto> roomList { get; set; } = new();
        public List<SearchDetailDto> HotelList { get; set; } = new();
    }
}
