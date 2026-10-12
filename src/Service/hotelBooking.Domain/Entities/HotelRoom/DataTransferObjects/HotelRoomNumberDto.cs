namespace hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
public class HotelRoomNumberDto
{
    public Guid Id { get; set; }
    public Guid HotelRoomTypeId { get; set; }
    public string RoomNumber { get; set; } = default!;
}
