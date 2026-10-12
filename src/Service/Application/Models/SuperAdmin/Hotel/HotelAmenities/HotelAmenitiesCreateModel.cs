namespace Application.Models.SuperAdmin.Hotel.HotelAmenities
{
    public class HotelAmenitiesCreateModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsProvided { get; set; }
        public bool IsPaid { get; set; }
        public double? Price { get; set; }
        public Guid HotelDetailsId { get; set; }
        public Guid AmenitiesId { get; set; }
    }
    public class HotelAmenitiesCreateListModel
    {
        public List<HotelAmenitiesCreateModel> AmenitiesList { get; set; }
    }
}
