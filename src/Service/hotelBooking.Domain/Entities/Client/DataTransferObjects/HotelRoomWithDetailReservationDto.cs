namespace hotelBooking.Domain.Entities.Client.DataTransferObjects;
public class HotelRoomWithDetailReservationDto
{
    public Guid BeddingRoomTypeMatrixId { get; set; }
    public Guid RatePlanId { get; set; }
    public Guid HotelId { get; set; }
    public Guid HotelRoomTypeId { get; set; }
    public int NoOfRoom { get; set; }
    public string RoomName { get; set; }
    public double PriceSelected { get; set; }
    public double Amount { get; set; }
    public int Adult { get; set; }
    public int Child { get; set; }
    public int Infant { get; set; }
    public bool CWB { get; set; }
    public bool CNB { get; set; }
    public List<MealPlanReservation> MealList { get; set; } = new();
    public List<RoomUserDetail> UserList { get; set; } = new();
}

public class MealPlanReservation
{
    public Guid MealTypeId { get; set; }
    public bool IsSelected { get; set; }
}

public class RoomUserDetail
{
    public string FullName { get; set; } = default!;
    public string Country { get; set; } = default!;
    public List<DocumentListModel> DocumentList { get; set; } = new();
}