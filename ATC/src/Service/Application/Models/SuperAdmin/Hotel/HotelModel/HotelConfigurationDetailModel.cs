namespace Application.Models.SuperAdmin.Hotel.HotelModel
{
    public class HotelConfigurationDetailModel
    {
        public Guid Id { get; set; }
        public int? TotalStories { get; set; }
        public int? ChildAge { get; set; }
        public int? InfantAge { get; set; }
        public int? GroupNumber { get; set; }
        public bool IsAllowOverBooking { get; set; }
        public string? HotelCurrency { get; set; }
        public Guid HotelDetailsId { get; set; }
        public List<HotelStoriesModel>? HotelStories { get; set; }
        public List<ChildUpdateModel> ChildConfig { get; set; }
    }

    public class HotelStoriesModel
    {
        public Guid Id { get; set; }
        public int FloorNo { get; set; }
        public string? Name { get; set; }
    }
}
