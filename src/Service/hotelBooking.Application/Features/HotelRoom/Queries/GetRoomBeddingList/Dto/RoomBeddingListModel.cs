namespace hotelBooking.Application.Features.HotelRoom.Queries.GetRoomBeddingList.Dto
{
    public class RoomBeddingListModel
    {
        public Guid HotelDetailsId { get; set; }
        public int TotalExtraBed { get; set; }
        public List<BasicRoomConfiguration> RoomTypeList { get; set; }
        public List<BasicRoomConfiguration> BeddingTypeList { get; set; }
    }

    public class BasicRoomConfiguration
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsProvided { get; set; }
    }
}
