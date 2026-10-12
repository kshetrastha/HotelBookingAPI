using Application.Enum;
using Application.Models.SuperAdmin.Hotel.Common;

namespace Application.Models.SuperAdmin.HotelRate.Cancellation
{
    public class HotelCancellationDetailModel: CoancellationOverrideDetail
    {
        public Guid Id { get; set; }
        public string CancellationName { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public string RoomTypeName { get; set; }
        public string Name { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string SelectedDays { get; set; }
        public int NoticeValue { get; set; }
        public CancellationNoticeType NoticeType { get; set; }
        public CancellationPenalityType PenaltyType { get; set; }
        public int? NumberOfNight { get; set; }
        public double? Amount { get; set; }
        public bool IsAmountPercentage { get; set; }
        public Guid CancellationPolicyId { get; set; }
        public Guid RatePlanId { get; set; }
        public int Priority { get; set; }
        public List<HotelDropdownModel> RoomTypeList { get; set; } = new List<HotelDropdownModel>();    
        public List<HotelDropdownModel> PolicyTypeList { get; set; } = new List<HotelDropdownModel>();  
        public List<Guid> Ids { get; set; }
        public string SelectedRoomTypes { get; set; }
    }
    public class CoancellationOverrideDetail
    {
        public string? ExtraPolicyName { get; set; }
        public string? PolicyName { get; set; }
        public Guid? ParentCancellationId { get; set; }
    }
}
