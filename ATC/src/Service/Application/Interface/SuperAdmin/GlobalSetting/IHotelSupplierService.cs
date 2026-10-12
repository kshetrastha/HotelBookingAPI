using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.GlobalSetting.HotelSupplierSetting;

namespace Application.Interface.SuperAdmin.GlobalSetting
{
    public interface IHotelSupplierService:  ITransientService
    {
       Task<List<HotelSupplierSettingDto>> GetAllAsync();
        Task<ResponseModel<string>> CreateUpdate(HotelSupplierSettingDto model);
        Task<HotelSupplierSettingDto> GetById(Guid Id);
        Task<ResponseModel<string>> AddHotel(InternalHotelListModel model);
        Task<ResponseModel<List<InternalHotelModel>>> GetHotelList(string SupplierId);
        Task<ResponseModel<string>> ChangeStatus(ToggleStatusModel model);
    }
}
