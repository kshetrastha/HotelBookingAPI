namespace hotelBooking.Domain.Entities.Booking.DataTransferObjects;
public class ReservationRoomListDto
{
    public string BookingNumber { get; set; }
    public List<ReservationRoomListDetailDto> RoomList { get; set; }
}

public class ReservationRoomListDetailDto
{
    public Guid Id { get; set; }
    public Guid HotelRoomTypeId { get; set; }
    public string RoomName { get; set; }
    public int NoOfRoom { get; set; }
    public int Adult { get; set; }
    public int Child { get; set; }
    public int Infant { get; set; }
}