namespace FrontDesk.Models.HotelSearch;

public class RoomWithAllotmentModel
{
    public string RatePlan { get; set; } = string.Empty;
    public string RateCode { get; set; } = string.Empty;
    public string RoomName { get; set; } = string.Empty;
    public int Allotments { get; set; }
    public Guid RatePlanId { get; set; }
    public Guid HotelDetailsId { get; set; }
    public Guid BeddingRoomTypeMatrixId { get; set; }
    public Guid HotelRoomTypeId { get; set; }
}
