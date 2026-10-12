using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.HotelRate.Cancellation;
using Application.Models.SuperAdmin.HotelRate.RatePlan;

namespace Application.Interface.SuperAdmin.HotelRate
{
    public interface IHotelCancellationService : ITransientService
    {
        Task<List<HotelDropdownModel>> GetRoomTypeList(Guid hotelId);
        Task<List<HotelDropdownModel>> GetPolicyList();
        Task<ResponseModel<string>> Create(CreateHotelCancellationModel model);
        Task<ResponseModel<List<HotelCancellationDetailModel>>> GetAllList(Guid ratePlanId);
        Task<HotelCancellationDetailModel> GetDetailById(Guid Id);
        Task<List<HotelCancellationDetailModel>> GetDetailListById(List<Guid> Ids);
        Task<ResponseModel<string>> Update(HotelCancellationUpdateModel model);
        Task<ResponseModel<string>> UpdateList(HotelCancellationSelectedUpdateModel model);
        Task<ResponseModel<string>> Delete(Guid Id);
        Task<ResponseModel<string>> OverrideCancellationUpdate(OverrideCancellationModel model);
        Task<ResponseModel<HotelCancellationDetailModel>> CheckPolicy(Guid PolicyId);

    }
}
