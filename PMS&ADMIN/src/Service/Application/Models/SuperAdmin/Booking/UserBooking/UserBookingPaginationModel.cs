using Application.Models.Common;
using Application.Models.SuperAdmin.Booking.Common;
using Application.Models.SuperAdmin.Payment.HotelTransaction;
using Application.Models.SuperAdmin.Tenant;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Booking.UserBooking
{
    public class UserBookingPaginationModel
    {
        public UserBookingPaginationModel() => PaginationSetting = new PaginationModel();
        public PaginationModel PaginationSetting { get; set; }
        public string UserId { get; set; }
        public string HotelDetailsId { get; set; } = (new Guid()).ToString();
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<SelectListItem> HoteList { get; set; } = new();
        [JsonIgnore]
        public List<BookingListDetailModel> DataList { get; set; }

        public Guid? SelectedApp { get; set; }
        [JsonIgnore]
        public List<TenantDto> TenantList { get; set; } = new List<TenantDto>();
    }
}
