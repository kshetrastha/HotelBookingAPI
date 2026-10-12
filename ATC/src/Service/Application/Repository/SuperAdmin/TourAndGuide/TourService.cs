using Application.Interface;
using Application.Interface.SuperAdmin.TourAndGuide;
using Application.Models.Common;
using Application.Models.SuperAdmin.TourGuide.TourModel;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace Application.Repository.SuperAdmin.TourAndGuide
{
    public class TourService : ITourService
    {
        private readonly IClientService _client;

        public TourService(IClientService client)
        {
            _client = client;
        }

        public async Task<ResponseModel<string>> Create(TourCreateUpdateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Tour/Create", model);
            return data;
        }

        public async Task<ResponseModel<string>> DeleteFile(Guid Id)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Media/DeleteFile", Id);
            return data;
        }

        public async Task<ResponseModel<string>> Edit(TourCreateUpdateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Tour/Edit", model);
            return data;
        }

        public async Task<TourPaginationModel> GetAll(TourPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<TourPaginationModel>>("Tour/GetList", model);
            return data.Data;
        }

        public async Task<TourCreateUpdateModel> GetDetail(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<TourCreateUpdateModel>>($"Tour/GetDetail?Id={Id}");
            return data.Data;
        }

        public async Task<ResponseModel<string>> SaveContent(TourContentModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Tour/UpdateContent",model);
            return data;
        }
    }
}
