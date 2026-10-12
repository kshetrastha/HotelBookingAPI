namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelConfiguration.Dto
{
    public class HotelConfigurationDetailModel
    {
        public Guid Id { get; set; }
        public int TotalStories { get; set; }
        public int? ChildAge { get; set; }
        public int? InfantAge { get; set; }
        public int? GroupNumber { get; set; }
        public bool IsAllowOverBooking { get; set; }
        public string HotelCurrency { get; set; }
        public Guid HotelDetailsId { get; set; }
        //public List<HotelStoriesModel>? HotelStories { get; set; }
        public List<ChildConfigModel>? ChildConfig { get; set; }
    }

    public class HotelStoriesModel
    {
        public Guid Id { get; set; }
        public int FloorNo { get; set; }
        public string? Name { get; set; }
    }

    public class ChildConfigModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int FromAge { get; set; }
        public int ToAge { get; set; }
    }
}
