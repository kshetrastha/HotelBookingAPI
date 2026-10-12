namespace Application.Models.SuperAdmin.Hotel.HotelModel
{
    public class HotelConfigurationUpdateModel : HotelConfigurationModel
    {
        public Guid Id { get; set; }
        public List<StoresUpdateModel> HotelStories { get; set; }
        public List<ChildUpdateModel> ChildConfig { get; set; }

    }
    public class StoresUpdateModel : StoresCreateModel
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; } = true;
    }
    public class ChildUpdateModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int FromAge { get; set; }
        public int ToAge { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
