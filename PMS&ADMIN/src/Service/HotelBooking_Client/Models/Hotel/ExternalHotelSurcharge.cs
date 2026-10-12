using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBooking_Client.Models.Hotel
{
    public class ExternalHotelSurcharge
    {
        public string Name { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string SelectedDays { get; set; }
        public double? Amount { get; set; }
        public bool IsAmountPercentage { get; set; }
        public SurChargeType SurChargeType { get; set; }
        public Guid SurChargeTypeId { get; set; }
        public int RoomCategory { get; set; }
        public int Source { get; set; }
        public Guid SurchargeId { get; set; }

    }
    public class SurChargeType
    {
        public required string Name { get; set; }
        public int AccommodationType { get; set; }
        public int AccommodationPeriodType { get; set; }
    }
}
