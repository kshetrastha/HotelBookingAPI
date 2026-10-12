using HotelBooking_Client.Models.Common;
using System.Text.Json.Serialization;

namespace HotelBooking_Client.Models.Loyalty
{
    public class LoyaltyPaginationModel
    {
        public LoyaltyPaginationModel() => PaginationSetting = new PaginationModel();
        public PaginationModel PaginationSetting { get; set; }
        public string UserId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        [JsonIgnore]
        public List<LoyaltyDetailDto> DataList { get; set; }
    }
    public class LoyaltyDetailDto
    {
        public Guid Id { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public string BookingNumber { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public decimal PointUsed { get; set; }
        public decimal PointGained { get; set; }
        public Guid ServiceId { get; set; }
        public string ServiceName { get; set; }
        public string Type { get; set; }
    }
}
