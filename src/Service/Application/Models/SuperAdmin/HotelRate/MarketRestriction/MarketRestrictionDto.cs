using Application.Models.SuperAdmin.Hotel.Common;

namespace Application.Models.SuperAdmin.HotelRate.MarketRestriction
{
    public class MarketRestrictionModel : HotelNameModel
    {
        public Guid RatePlanId { get; set; }
        public List<MarketRestrictionDto> DataList { get; set; }
    }
    public class MarketRestrictionDto
    {
        public Guid Id { get; set; }
        public decimal Surcharge { get; set; }
        public bool IsSurchargePercentage { get; set; }
        public bool IsSelected { get; set; }
        public Guid GroupNameId { get; set; }
        public Guid RatePlanId { get; set; }
        public string Name { get; set; }
    }
}
