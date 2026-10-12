namespace Application.Models.SuperAdmin.Hotel.HotelModel
{
    public class HotelConfigurationCreateModel : HotelConfigurationModel
    {
        public List<StoresCreateModel> HotelStories { get; set; }
        public List<ChildCreateModel> ChildConfig { get; set; }

    }
    public class StoresCreateModel
    {
        public int? FloorNo { get; set; }
        public string? Name { get; set; }
    }
    public class HotelConfigurationModel
    {
        public Guid HotelDetailsId { get; set; }
        public int? TotalStories { get; set; }
        public int? ChildAge { get; set; }
        public int? InfantAge { get; set; }
        public int? GroupNumber { get; set; }
        public bool IsAllowOverBooking { get; set; }
        public string? HotelCurrency { get; set; }
    }
    public class ChildCreateModel
    {
        public string Name { get; set; }
        public int FromAge { get; set; }
        public int ToAge { get; set; }
    }

}
