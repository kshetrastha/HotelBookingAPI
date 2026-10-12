using Application.Enum;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Amenities;
using Application.Models.SuperAdmin.Tenant;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Payment.HotelTransaction
{
    public class HotelTransactionPaginationModel
    {
        public HotelTransactionPaginationModel() => PaginationSetting = new PaginationModel();

        public PaginationModel PaginationSetting { get; set; }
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
        public PaymentStatusEnum PaymentStatus { get; set; }
        public PaymentStatusEnum HotelPaymentStatus { get; set; }
        public bool IsWalkIn { get; set; }
        public decimal Commission { get; set; }
        public PaymentStatusEnum CommissionStatus { get; set; }
    }

}
