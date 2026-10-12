using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Models.Users
{
    public class AssignHotelAddUpdateModel
    {
        public List<Guid> HotelId { get; set; }
        public Guid userId { get; set; }
        public List<SelectListItem> HotelList { get; set; }
    }
}
