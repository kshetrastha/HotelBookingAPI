namespace hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
public class FrontDeskAllotmentModel
{
    public Guid Id { get; set; }
    public Guid RoomTypeId { get; set; }
    public DateOnly Date { get; set; }
    public int Allotments { get; set; }
    public int BookedRoom { get; set; }
    public int SharedAllotment { get; set; }
    public int Available
    {
        get
        {
            return Allotments - BookedRoom;
        }
    }
}
