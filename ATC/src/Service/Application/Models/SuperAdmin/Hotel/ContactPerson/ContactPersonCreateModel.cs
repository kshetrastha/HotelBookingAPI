using Application.Models.Common;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Models.SuperAdmin.Hotel.ContactPerson
{
    public class ContactPersonCreateModel
    {
        public string? Name { get; set; }
        public Guid ContactType { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public Guid HotelDetailsId { get; set; }
        //public List<RegionDropdownModel> ContactList { get; set; }
        public List<SelectListItem> ContactList { get; set; }


    }
}
