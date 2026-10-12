using Application.Models.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.HotelRate.Allotment;
using Application.Models.SuperAdmin.HotelRoom.HotelRoomInventory;

namespace Application.Models.SuperAdmin.HotelRate.RatePlan
{
    public class RatePlanDetailModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string Code { get; set; } = default!;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public List<InventoryDtoForRate> RateList { get; set; }
        public List<InventoryDtoForAllotment> AllotmentList { get; set; }
        public List<MealPlanDetailModel> MealPlan { get; set; }
        public List<HotelDropdownModel> MealTypeList { get; set; }
        public List<HotelDropdownModel> ChildAgeList { get; set; }
    }

    public class RatesDetailModel
    {
        public Guid Id { get; set; }
        public Guid BeddingRoomTypeMatrixId { get; set; }
        public string Name { get; set; }
        public Guid HotelBeddingTypeId { get; set; }
        public string HotelBeddingName { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public string HotelRoomName { get; set; }
        public DateOnly Date { get; set; }
        public string Day { get; set; } = default!;
        public decimal Amount { get; set; }
        public decimal? Markup { get; set; }
        public bool IsMarkupPercentage { get; set; }
        public List<MealPlanDetailModel> MealPlan { get; set; } = new();
        public List<ExtraBedDetailModel> ExtraBed { get; set; } = new();
        public string MarkupText
        {
            get
            {
                return Markup != null ? IsMarkupPercentage ? Markup + "%" : "$" + Markup : "N/A";
            }
        }
    }
}

