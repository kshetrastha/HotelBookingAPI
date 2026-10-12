namespace Application.Models.SuperAdmin.Hotel.Common
{
    public class HotelDropdownModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
    public class HotelDropdownWithSelection : HotelDropdownModel
    {
        public bool IsSelected { get; set; }
    }
}
