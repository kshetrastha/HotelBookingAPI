using Application.Interface;
using Application.Interface.SuperAdmin.Master;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.HotelChain;

namespace Application.Repository.SuperAdmin.Master.HotelChain
{
    public class HotelChainRepository : IHotelChainService
    {
        private readonly IClientService _client;

        public HotelChainRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<ResponseModel<string>> Create(HotelChainCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Master/HotelChain/Create", model);
            return data;
        }

        public async Task<ResponseModel<string>> Update(HotelChainUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Master/HotelChain/Update", model);
            return data;
        }

        public async Task<HotelChainDto> GetById(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<HotelChainDto>>($"Master/HotelChain/GetDetail?Id={Id}");
            return data.Data;
        }

        public async Task<HotelChainPaginationModel> GetAll(HotelChainPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<HotelChainPaginationModel>>("Master/HotelChain/GetList", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }

        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Master/HotelChain/Delete?Id={Id}");
            return data;
        }
    }
}
