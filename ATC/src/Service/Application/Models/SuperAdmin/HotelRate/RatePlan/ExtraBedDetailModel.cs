using Application.Models.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.HotelRoom.HotelRoomInventory;

namespace Application.Models.SuperAdmin.HotelRate.RatePlan
{
    public class ExtraBedDetailModel
    {
        public Guid ExtraBedId { get; set; }
        public bool IsIncluded { get; set; }
        public decimal? Charge { get; set; }
        public decimal? Markup { get; set; }
        public bool IsMarkupPercentage { get; set; }
        public string MealType { get; set; }
        public List<ExtraBedChildDetailModel> ChildExtraBed { get; set; } = new();


        public List<HotelDropdownModel> ChildList { get; set; } = new List<HotelDropdownModel> { };
        public List<HotelDropdownModel> MealTypeList { get; set; } = new List<HotelDropdownModel> { };
        public List<InventoryDtoForRate> RateList { get; set; }

        public string SelectedDays { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public Guid MealTypeId { get; set; }
        public string BeddingRoomTypeMatrixIdList { get; set; }
        public Guid RatePlanId { get; set; }
        public string MealTypeIds { get; set; }
        public string MarkUpForCalender
        {
            get
            {
                string chargeStr = Charge?.ToString() ?? "0";
                string markupStr = Markup?.ToString() ?? "0";

                return $"{chargeStr}({(IsMarkupPercentage ? $"{markupStr}% m/u" : $"${markupStr} m/u")})";
            }
        }
    }

    public class ExtraBedChildDetailModel
    {
        public Guid ChildEBId { get; set; }
        public int FromAge { get; set; }
        public int ToAge { get; set; }
        public decimal? ChCharge { get; set; }
        public decimal? ChMarkup { get; set; }
        public bool ChIsMarkupPercentage { get; set; }
        public string ChildText { get; set; }
        public int counter { get; set; }
        public int childCounter { get; set; }
        public string MarkUpForChildCalender
        {
            get
            {
                string chargeStr = ChCharge?.ToString() ?? "0";
                string markupStr = ChMarkup?.ToString() ?? "0";

                return $"{chargeStr}({(ChIsMarkupPercentage ? $"{markupStr}% m/u" : $"${markupStr} m/u")})";
            }
        }
    }
}
