using Application.Interface;
using Application.Interface.SuperAdmin.HotelRate;
using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRate.MarketRestriction;

namespace Application.Repository.SuperAdmin.HotelRate
{
    public class MarketRestrictionService : IMarketRestrictionService
    {
        private readonly IClientService _client;

        public MarketRestrictionService(IClientService client)
        {
            _client = client;
        }

        public async Task<List<MarketRestrictionDto>> GetList(Guid ratePlanId)
        {
            var data = await _client.GetAsync<ResponseModel<List<MarketRestrictionDto>>>($"Hotel/MarketRestriction/GetList?RatePlanId={ratePlanId}");
            return data.Data;
        }

        public async Task<ResponseModel<string>> Update(MarketRestrictionModel data)
        {
            return await _client.PutAsync<ResponseModel<string>>($"Hotel/MarketRestriction/Update", data);
        }
    }
}
