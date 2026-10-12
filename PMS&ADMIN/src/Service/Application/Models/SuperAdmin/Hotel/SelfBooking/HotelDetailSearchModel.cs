using Application.Models.Common;

namespace Application.Models.SuperAdmin.Hotel.SelfBooking
{
    public class HotelDetailSearchModel : BasicHotelSearchModel
    {
        public Guid Id { get; set; }
        public string Description { get; set; }
        public int Star { get; set; }
        public int EstablishedYear { get; set; }
        public List<BeddingRoomTypeSearchModel> BeddingList { get; set; }
    }
}
