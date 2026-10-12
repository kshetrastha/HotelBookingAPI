using Application.Models.SuperAdmin.Hotel.Common;

namespace Application.Models.Common
{
    public class BasicHotelSearchModel : HotelNameModel
    {
        public DateOnly CheckInDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public DateOnly CheckOutDate { get; set; } = (DateOnly.FromDateTime(DateTime.Now)).AddDays(1);
        public int Room { get; set; } = 1;
        public int Adult { get; set; } = 1;
        public int Child { get; set; }
    }
}
