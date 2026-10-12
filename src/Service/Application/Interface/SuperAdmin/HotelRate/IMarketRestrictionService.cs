using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRate.MarketRestriction;

namespace Application.Interface.SuperAdmin.HotelRate
{
    public interface IMarketRestrictionService : ITransientService
    {
        Task<List<MarketRestrictionDto>> GetList(Guid ratePlanId);
        Task<ResponseModel<string>> Update(MarketRestrictionModel data);
    }
}
