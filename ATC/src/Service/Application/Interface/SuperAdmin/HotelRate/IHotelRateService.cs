using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.HotelRate.Chargeables;
using Application.Models.SuperAdmin.HotelRate.RatePlan;

namespace Application.Interface.SuperAdmin.HotelRate
{
    public interface IHotelRateService : ITransientService
    {
        Task<List<RatePlanListModel>> GetAll(Guid hotelId);
        Task<RatePlanDetailModel> GetDetail(Guid ratePlanId);
        Task<ResponseModel<string>> Create(RatePlanModal model);
        Task<ResponseModel<string>> UpdateRate(RatePlanUpdateModel model);
        Task<ResponseModel<string>> UpdateRateDetail(RatesDetailModel model);
        Task<ResponseModel<List<RatesDetailModel>>> GetList(RatesDetailSearchModel model);
        Task<ResponseModel<List<ChargeablesDto>>> GetChargeables(Guid ratePlanId);
        Task<ResponseModel<ChargeablesAddUpdateModel>> GetChargeableDetail(Guid Id);
        Task<ResponseModel<string>> AddUpdateChargeable(ChargeablesAddUpdateModel model);
        Task<List<HotelDropdownModel>> GetList(Guid HotelId);
        Task<ResponseModel<string>> DeleteChargeables(Guid Id);
        Task<List<HotelDropdownModel>> ChildAgeDropdown(Guid hotelId);
        Task<ResponseModel<string>> AddMealType(UpdateMealPlanModel Model);
        Task<ResponseModel<string>> AddExtraBed(UpdateExtraBedModel Model);


    }
}
