using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.ExternalHotelSurcharges;
using Application.Models.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.HotelRate.RatePlan;
using Application.Models.SuperAdmin.HotelRate.Surcharge;

namespace Application.Interface.SuperAdmin.HotelRate
{
    public interface ISurChargeService: ITransientService
    {
        Task<List<HotelDropdownModel>> GetSurchargeDropdown();
        Task<ResponseModel<string>> Create(SurChargeCreateModel model);
        Task<SurChargeDetailModel> GetDetail(Guid Id);
        Task<List<SurChargeDetailModel>> GetAll(Guid ratePlanId);
        Task<ResponseModel<string>> Update(UpdateSurChargeModel model);
        Task<ResponseModel<string>> Delete(Guid Id);
        Task<List<SurChargeDetailModel>> GetDetailListById(List<Guid> Ids);
        Task<ResponseModel<string>> UpdateList(UpdateSurchargeListUpdateModel model);

        Task<SurchargePaginationModel> getAllExternalSurcharge(SurchargePaginationModel model);
        Task<ResponseModel<string>> CreateExternalSurcharge(CreateExternalSurchargeModel data);
        Task<ResponseModel<string>> UpdateExternalSurcharge(UpdateExternalSurchargeModel data);
        Task<ResponseModel<SurchargeListModel>> GetExternalSurchargeDetail(Guid id);
    }
}
