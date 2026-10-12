using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRate.HotelRestriction;

namespace Application.Interface.SuperAdmin.HotelRate
{
    public interface IHotelRestrictionService : ITransientService
    {
        Task<ResponseModel<string>> Create(HotelRestrictionCreateModel model);
        Task<ResponseModel<List<HotelRestrictionDetailModel>>> GetList(Guid ratePlanId);
        Task<HotelRestrictionDetailModel> GetDetail(Guid Id);
        Task<ResponseModel<string>>Update(UpdateHotelRestrictionModel model);
        Task<ResponseModel<string>> Delete(Guid Id);
        Task<List<HotelRestrictionDetailModel>> EditSelected(List<Guid> Ids);
        Task<ResponseModel<string>> UpdateList(UpdateRestrictionListModel model);
    }
}
