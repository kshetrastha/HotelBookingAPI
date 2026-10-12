using Application.Interface;
using Application.Interface.SuperAdmin.Destination;
using Application.Models.Common;
using Application.Models.SuperAdmin.Destination.PopularDestination;

namespace Application.Repository.SuperAdmin.Destination
{
    public class PopDestinService : IPopDestinService
    {
        private readonly IClientService _client;

        public PopDestinService(IClientService client)
        {
            _client = client;
        }

        public async Task<ResponseModel<Guid>> AddUpdate(PopularDestinationDto model)
        {
            model.Country = model.State = string.Empty;
            var data = await _client.PostAsync<ResponseModel<Guid>>("PopularDestination/AddUpdate", model);
            return data;
        }

        public async Task<PopularDestinationPaginationModel> GetAll(PopularDestinationPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<PopularDestinationPaginationModel>>("PopularDestination/GetList", model);
            return data.Data;
        }

        public async Task<PopularDestinationDto> GetDetail(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<PopularDestinationDto>>($"PopularDestination/GetDetail?Id={Id}");
            return data.Data;
        }
    }
}
