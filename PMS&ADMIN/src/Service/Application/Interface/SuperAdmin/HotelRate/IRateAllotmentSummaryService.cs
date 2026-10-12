using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRate.RateAllotmentSummary;
using Application.Models.SuperAdmin.HotelRate.RatePlan;

namespace Application.Interface.SuperAdmin.HotelRate
{
    public interface IRateAllotmentSummaryService: ITransientService
    {
        Task<ResponseModel<List<RateAllotmentSummaryModel>>> GetList(RatesDetailSearchModel model);

    }
}
