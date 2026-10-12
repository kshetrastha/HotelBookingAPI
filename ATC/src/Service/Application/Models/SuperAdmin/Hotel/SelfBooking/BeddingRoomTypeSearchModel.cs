using Application.Helpers;

namespace Application.Models.SuperAdmin.Hotel.SelfBooking
{
    public class BeddingRoomTypeSearchModel
    {
        public Guid Id { get; set; }
        public double Amount { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Guid HotelDetailsId { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public string FileURL { get; set; }
        public string ContentType { get; set; }
        public List<RateList> Rates { get; set; }
    }
    public class RateList
    {
        public Guid RateplanId { get; set; }
        public double Amount { get; set; }
        public int MaxAdultOccupancy { get; set; }
        public int MaxChildOccupancy { get; set; }
        public int Allotments { get; set; }
    }
}
