using Application.Interface;
using Application.Interface.SuperAdmin.Master;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.BoardBasis;

namespace Application.Repository.SuperAdmin.Master.BoardBasis
{
    public class BoardBasisRepository : IBoardBasisService
    {
        private readonly IClientService _client;
        public BoardBasisRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<ResponseModel<string>> Create(BoardBasisCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Master/BoardBasis/Create", model);
            return data;
        }

        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Master/BoardBasis/Delete?Id={Id}");
            return data;
        }

        public async Task<BoardBasisPaginationModel> GetAll(BoardBasisPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<BoardBasisPaginationModel>>("Master/BoardBasis/GetList", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }

        public async Task<BoardBasisDto> GetById(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<BoardBasisDto>>($"Master/BoardBasis/GetDetail?Id={Id}");
            return data.Data;
        }

        public async Task<ResponseModel<string>> Update(BoardBasisUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Master/BoardBasis/Update", model);
            return data;
        }
    }
}
