using FrontDesk.Enum;
using FrontDesk.Models.Common;
using FrontDesk.Models.Tenant;
using System.Text.Json.Serialization;

namespace FrontDesk.Models.Booking;

public class HotelTransactionPaginationModel
{
    public HotelTransactionPaginationModel() => PaginationSetting = new PaginationModel();

    public PaginationModel PaginationSetting { get; set; }
    public Guid HotelId { get; set; }
    public DateOnly? startDate { get; set; }
    public DateOnly? endDate { get; set; }
    public Guid? SelectedApp { get; set; }
    [JsonIgnore]
    public List<HotelTransactionDetailModel> TransactionList { get; set; }
    [JsonIgnore]
    public List<TenantDto> TenantList { get; set; } = new List<TenantDto>();
}

public class HotelTransactionDetailModel
{
    public Guid Id { get; set; }
    public Guid HotelDetailsId { get; set; }
    public Guid BookingDetailId { get; set; }
    public DateOnly CheckInDate { get; set; }
    public DateOnly CheckOutDate { get; set; }
    public string HotelName { get; set; }
    public string BookingNumber { get; set; } = null!;
    public decimal TotalAmount { get; set; }
    public decimal HotelAmount { get; set; }
    public decimal ComissionPercentage { get; set; }
    public BookingStatusEnum BookingStatus { get; set; }
    public PaymentStatusEnum PaymentStatus { get; set; }
    public PaymentStatusEnum HotelPaymentStatus { get; set; }
    public bool IsWalkIn { get; set; }
    public decimal Commission { get; set; }
    public PaymentStatusEnum CommissionStatus { get; set; }
    public Guid? TenantId { get; set; }
    public string TenantName { get; set; } = string.Empty;
}