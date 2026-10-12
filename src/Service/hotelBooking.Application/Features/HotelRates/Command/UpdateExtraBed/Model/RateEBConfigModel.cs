namespace hotelBooking.Application.Features.HotelRates.Command.UpdateExtraBed.Model
{
    public class RateEBConfigModel
    {
        public bool IsIncluded { get; set; }
        public int Pax { get; set; }
        public decimal? Charge { get; set; }
        public decimal? Markup { get; set; }
        public bool IsMarkupPercentage { get; set; }
        public Guid MealTypeId { get; set; }

        public List<RateChildEBConfigModel> ChildExtraBedConfig { get; set; } = new List<RateChildEBConfigModel>(); 

        public List<Guid> BeddingRoomTypeMatrixIds { get; set; }
    }

    public class RateChildEBConfigModel
    {
        public decimal? Charge { get; set; }
        public decimal? Markup { get; set; }
        public bool IsMarkupPercentage { get; set; }
        public Guid ChildConfigId { get; set; }
        public Guid? MealPlanId { get; set; }
    }
}
