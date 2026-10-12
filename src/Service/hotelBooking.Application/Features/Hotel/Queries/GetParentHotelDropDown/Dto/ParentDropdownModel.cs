namespace hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto
{
    public class ParentDropdownModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }

    public class ParentDropdownModelWithSelection : ParentDropdownModel
    {
        public bool IsSelected { get; set; }
    }
}
