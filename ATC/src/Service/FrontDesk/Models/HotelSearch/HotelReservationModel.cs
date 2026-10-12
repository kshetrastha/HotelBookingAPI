using FrontDesk.Enum;

namespace FrontDesk.Models.HotelSearch;

public class HotelReservationModel
{
    public DateOnly CheckInDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public DateOnly CheckOutDate { get; set; } = DateOnly.FromDateTime(DateTime.Now.AddDays(1));
    public Guid HotelDetailsId { get; set; }
    public int Room { get; set; }
    public int Adult { get; set; }
    public int Child { get; set; }
    //public int BookingType { get; set; }
    public decimal PaidAmount { get; set; }
    public PaymentStatusEnum PaymentStatus { get; set; }
    public ContactPersonDetailDto ContactPerson { get; set; } = new();
    public virtual List<BookHotelRoomModel> RoomList { get; set; } = new();
}

public class BookHotelRoomModel
{
    public Guid BeddingRoomTypeMatrixId { get; set; }
    public Guid RatePlanId { get; set; }
    public Guid HotelId { get; set; }
    public Guid HotelRoomTypeId { get; set; }
    public int NoOfRoom { get; set; }
    public string RoomName { get; set; }
    public double PriceSelected { get; set; } = 0;
    public double Amount { get; set; }
    public int Adult { get; set; }
    public int? Child { get; set; }
    public int? Infant { get; set; }
}