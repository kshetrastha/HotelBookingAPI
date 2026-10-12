namespace Application.Models.SuperAdmin.HotelRoom.HotelBedding
{
    public class HotelBeddingCreateModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int? Occupancy { get; set; }
        public bool IsShared { get; set; }
        public bool IsProvided { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public Guid BeddingTypeId { get; set; }
    }

    public class HotelBeddingCreateListModel
    {
        public List<HotelBeddingCreateModel> BeddingList { get; set; }
    }

}
