namespace hotelBooking.Domain.Entities.Client.DataTransferObjects;

public class SelectedHotelRoomDto
{
    public Guid Id { get; set; }
    public Guid BeddingRoomTypeMatrixId { get; set; }
    public Guid RatePlanId { get; set; }
    public Guid HotelId { get; set; }
    public Guid HotelRoomTypeId { get; set; }
    public string? HotelName { get; set; }
    public int NoOfRoom { get; set; }
    public string RoomName { get; set; }
    public double PriceSelected { get; set; }
    public double DisplayPrice { get; set; } // converted price
    public string Currency { get; set; } = string.Empty;

    public double Amount { get; set; }
    public int Adult { get; set; }
    public int Child { get; set; }
}