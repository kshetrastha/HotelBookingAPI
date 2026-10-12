using Application.Interface;
using Application.Interface.SuperAdmin.HotelRate;
using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRate.RateAllotmentSummary;
using Application.Models.SuperAdmin.HotelRate.RatePlan;

namespace Application.Repository.SuperAdmin.HotelRate
{
    public class RateAllotmentSummaryRepository: IRateAllotmentSummaryService
    {
        private readonly IClientService _client;

        public RateAllotmentSummaryRepository(IClientService client)
        {
            _client = client;
        }
        public async Task<ResponseModel<List<RateAllotmentSummaryModel>>> GetList(RatesDetailSearchModel model)
        {
            var data = await _client.GetAsync<ResponseModel<List<RateAllotmentSummaryModel>>>($"Hotel/Rate/RateAllotmentSummary?RatePlanId={model.RatePlanId}" +
                $"&RoomTypeId={model.RoomTypeId}&StartDate={model.StartDate}&EndDate={model.EndDate}");
            return data;
        }
    }
}
