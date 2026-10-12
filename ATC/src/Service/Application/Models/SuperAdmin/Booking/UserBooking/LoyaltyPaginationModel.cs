using Application.Models.Common;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Booking.UserBooking
{
    public class LoyaltyPaginationModel
    {
        public LoyaltyPaginationModel() => PaginationSetting = new PaginationModel();
        public PaginationModel PaginationSetting { get; set; }
        public string UserId { get; set; }
        public string HotelDetailsId { get; set; } = (new Guid()).ToString();
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<SelectListItem> HoteList { get; set; } = new();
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
