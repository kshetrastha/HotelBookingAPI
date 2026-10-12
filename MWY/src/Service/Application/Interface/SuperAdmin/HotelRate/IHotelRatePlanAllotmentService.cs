using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRate.Allotment;
using Application.Models.SuperAdmin.HotelRate.RatePlan;

namespace Application.Interface.SuperAdmin.HotelRate
{
    public interface IHotelRatePlanAllotmentService: ITransientService
    {
        Task<ResponseModel<string>> UpdateRateAllotment(RatPlaneAllotmentUpdateModel model);
        //Task<RatesDetailSearchModel> GetDetail(Guid ratePlanId);
        Task<ResponseModel<List<AllotmentDetailModel>>> GetList(RatesDetailSearchModel model);

        Task<List<InventoryDtoForAllotment>> GetListForAllotment(Guid hotelId, Guid ratePlanId, Guid RoomTypeId);
        Task<ResponseModel<string>> UpdateAllotment(AllotmentDetailModel model);
    }
}
