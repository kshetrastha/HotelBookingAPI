namespace Application.Models.SuperAdmin.Hotel.HotelFacilities
{
    public class HotelFacilitiesCreateModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsProvided { get; set; }
        public bool IsPaid { get; set; }
        public double? Price { get; set; }
        public Guid HotelDetailsId { get; set; }
        public Guid FacilitiesId { get; set; }
    }
    public class HotelFacilitiesCreateListModel
    {
        public List<HotelFacilitiesCreateModel> FacilitiesList { get;set; }
    }
}
