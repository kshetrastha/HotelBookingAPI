using Application.Enum;
using Application.Models.SuperAdmin.HotelRate.RatePlan;

namespace Application.Models.SuperAdmin.HotelRate.RateAllotmentSummary
{
    public class RateAllotmentSummaryModel
    {
        public Guid BeddingRoomTypeMatrixId { get; set; }
        public string Name { get; set; } 
        public Guid HotelBeddingTypeId { get; set; }
        public string HotelBeddingName { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public string HotelRoomName { get; set; }
        public DateOnly Date { get; set; }
        public string Day { get; set; } = default!;

        //Rate Details
        public Guid RateId { get; set; }
        public decimal Amount { get; set; }
        public decimal? Markup { get; set; }
        public bool IsMarkupPercentage { get; set; }
        public string MarkupText
        {
            get
            {
                return Markup != null ? IsMarkupPercentage ? Markup + "%" : "$" + Markup : "N/A";
            }
        }

        //Allotment Details
        public Guid AllotmentId { get; set; }
        public int? AllotmentType { get; set; }
        public int CutOffDays { get; set; }
        public bool? OnRequest { get; set; }
        public int Allotments { get; set; }
        public bool? IsExtraBedAvailable { get; set; }
        public int SharedAllotment { get; set; }
        public int BookedRoom { get; set; }
        public string AllotmentTypeText
        {
            get
            {
                return AllotmentType.HasValue ? ((AllotmentTypeEnum)AllotmentType.Value).ToString() : (AllotmentTypeEnum.Normal).ToString();
            }
        }

        public List<MealPlanDetailModel> MealPlan { get; set; } = new();
        public List<ExtraBedDetailModel> ExtraBed { get; set; } = new();
    }
}
