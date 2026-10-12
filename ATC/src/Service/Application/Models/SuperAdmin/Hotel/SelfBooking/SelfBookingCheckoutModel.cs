using Application.Enum;
using Application.Models.Common;

namespace Application.Models.SuperAdmin.Hotel.SelfBooking
{
    public class SelfBookingCheckoutModel : BasicHotelSearchModel
    {
        public int? Nationality { get; set; }
        public List<BookHotelRoomModel> roomList { get; set; } = new();
        public ContactPersonDetailModel ContactPerson { get; set; } = new();
        public decimal PaidAmount { get; set; }
        public PaymentStatusEnum PaymentStatus { get; set; }
        public double GetTotalAmount()
        {
            return roomList != null && roomList.Any() ? roomList.Sum(x => (x.NoOfRoom * x.Amount)) : 0;
        }
    }
}
