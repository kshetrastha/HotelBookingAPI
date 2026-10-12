using Application.Interface;
using Application.Interface.Common;
using Application.Interface.SuperAdmin.Master;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.HotelChain;
using Application.Models.SuperAdmin.Master.HotelSubChain;

namespace Application.Repository.SuperAdmin.Master.HotelSubChain
{
    public class HotelSubChainRepository : IHotelSubChainService
    {
        private readonly IClientService _client;
        public HotelSubChainRepository(IClientService client)
        {
            _client = client;
        }


        public async Task<ResponseModel<string>> Create(HotelSubChainCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Master/HotelSubChain/Create", model);
            return data;
        }

        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Master/HotelSubChain/Delete?Id={Id}");
            return data;
        }

        public async Task<HotelSubChainPaginationModel> GetAll(HotelSubChainPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<HotelSubChainPaginationModel>>("Master/HotelSubChain/GetList", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }

        public async Task<HotelSubChainDto> GetById(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<HotelSubChainDto>>($"Master/HotelSubChain/GetDetail?Id={Id}");
            return data.Data;
        }

        public async Task<ResponseModel<string>> Update(HotelSubChainUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Master/HotelSubChain/Update", model);
            return data;
        }
    }
}
