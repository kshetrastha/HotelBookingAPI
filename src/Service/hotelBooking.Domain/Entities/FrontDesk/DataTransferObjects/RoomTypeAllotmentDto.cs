namespace hotelBooking.Domain.Entities.FrontDesk.DataTransferObjects;
public class RoomTypeAllotmentDto
{
    public string RatePlan { get; set; } = string.Empty;
    public string RateCode { get; set; } = string.Empty;
    public string RoomName { get; set; } = string.Empty;
    public int Allotments { get; set; }
    public Guid HotelRoomTypeId { get; set; }
    public Guid RatePlanId { get; set; }
    public Guid HotelDetailsId { get; set; }
    public Guid BeddingRoomTypeMatrixId { get; set; }
}
