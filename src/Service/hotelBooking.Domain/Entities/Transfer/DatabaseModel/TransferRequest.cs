using hotelBooking.Domain.Entities.Booking.DatabaseModel;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Transfer.DatabaseModel;

[Table("Request", Schema = "Transfer")]
public class TransferRequest : EntityBase
{
    public Guid From { get; set; }
    public Guid To { get; set; }
    public DateOnly CheckInDate { get; set; }
    public TimeOnly CheckInTime { get; set; }
    public double PerAdult { get; set; }
    public double PerChild { get; set; }

    public TransferPriceTypeEnum PricingType { get; set; }
    public Guid PriceTypeId { get; set; }
    public Guid? VehicleTypeId { get; set; }
    public int? VehicleCount { get; set; }

    [ForeignKey("BookingDetailId")]
    public BookingDetail BookingDetail { get; set; } = default!;
    public Guid BookingDetailId { get; set; }

    [ForeignKey("TransferDetailId")]
    public TransferDetail TransferDetail { get; set; } = default!;
    public Guid TransferDetailId { get; set; }
}
