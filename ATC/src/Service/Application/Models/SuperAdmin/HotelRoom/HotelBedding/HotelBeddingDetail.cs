namespace Application.Models.SuperAdmin.HotelRoom.HotelBedding
{
    public class HotelBeddingDetail
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsProvided { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public Guid BeddingTypeId { get; set; }
    }
}
