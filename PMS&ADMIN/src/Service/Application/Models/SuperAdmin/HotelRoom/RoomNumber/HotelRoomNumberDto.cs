namespace Application.Models.SuperAdmin.HotelRoom.RoomNumber;

public class HotelRoomNumberDto
{
    public Guid Id { get; set; }
    public string RoomNumber { get; set; } = default!;
}

public class CreateUpdateHotelRoomNumber
{
    public Guid HotelRoomTypeId { get; set; }
    public List<HotelRoomNumberDto> DataList { get; set; } = new();
}