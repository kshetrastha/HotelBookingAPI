using Application.Interface;
using Application.Interface.SuperAdmin.GlobalSetting;
using Application.Models.Common;
using Application.Models.SuperAdmin.GlobalSetting.HotelSupplierSetting;

namespace Application.Repository.SuperAdmin.GlobalSetting
{
    public class HotelSupplierService : IHotelSupplierService
    {
        IClientService _clientService;

        public HotelSupplierService(IClientService clientService)
        {
            _clientService = clientService;
        }

        public async Task<List<HotelSupplierSettingDto>> GetAllAsync()
        {
            var data = await _clientService.GetAsync<ResponseModel<List<HotelSupplierSettingDto>>>("HotelSupplierSetting/GetAll");
            return data.Data;
        }
        public async Task<HotelSupplierSettingDto> GetById(Guid Id)
        {
            var data = await _clientService.GetAsync<ResponseModel<HotelSupplierSettingDto>>($"HotelSupplierSetting/GetById?id={Id}");
            return data.Data;
        }
        public async Task<ResponseModel<string>> CreateUpdate(HotelSupplierSettingDto model)
        {
            var data = await _clientService.PostAsync<ResponseModel<string>>("HotelSupplierSetting/Create",model);
            return data;
        }
        public async Task<ResponseModel<string>> AddHotel(InternalHotelListModel model)
        {
            var data = await _clientService.PostAsync<ResponseModel<string>>("HotelSupplierSetting/AddInternalHotel", model);
            return data;
        }
        public async Task<ResponseModel<List<InternalHotelModel>>> GetHotelList(string SupplierId)
        {
            var data = await _clientService.GetAsync<ResponseModel<List<InternalHotelModel>>>($"HotelSupplierSetting/GetInternalHotelList?SupplierId={SupplierId}");
            return data;
        }
        public  async Task<ResponseModel<string>> ChangeStatus(ToggleStatusModel model)
        {
            var data = await _clientService.PostAsync<ResponseModel<string>>($"HotelSupplierSetting/ChangeInternalHotelStatus", model);
            return data;
        }
    }
}
