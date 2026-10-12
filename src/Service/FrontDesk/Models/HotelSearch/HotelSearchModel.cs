using FrontDesk.Models.Common;

namespace FrontDesk.Models.HotelSearch;

public class HotelSearchModel : BasicSearchModel
{
    public DateOnly CheckOutDate { get; set; }
    public int Room { get; set; }
    public Guid HotelDetailsId { get; set; }
}
