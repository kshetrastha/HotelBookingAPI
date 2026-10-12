using HotelBooking_Client.Configuration.ConfigModels;
using HotelBooking_Client.Exceptions;
using HotelBooking_Client.Interface;
using HotelBooking_Client.Models.Common;
using HotelBooking_Client.Models.PrologueAPI;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RestSharp;
using RestSharp.Serializers.NewtonsoftJson;
using System.Net;
using System.Text;

namespace HotelBooking_Client.Repository
{
    public class PrologueAPIService : IPrologueAPIService
    {
        private readonly IClientService _clientService;

        public PrologueAPIService(IClientService clientService)
        {
            this._clientService = clientService;
        }

        public async Task<List<PrologueCity>> GetCitiesAsync(string CountryCode, CancellationToken cancellationToken = default)
        {
            var response =await _clientService.PostAsync<ResponseModel<List<PrologueCity>>>($"TravelPrologue/GetCities", new { CountryCode  = CountryCode });
            if(response.Succeeded)
            {
                return response.Data;
            }
            return new();
        }
        public async Task<SearchTpHotelListDetailsResponse> GetHotelLists(PTHotelSearchModel model)
        {
            var response = await _clientService.PostAsync<ResponseModel<SearchTpHotelListDetailsResponse?>>($"TravelPrologue/GetHotelList", model);
            if (response.Succeeded)
            {
                return response.Data??new();
            }
            return new();
        }
        public async Task<Tp_HotelDetailsModel> GetHotelDetails(TPHotelDetailModel model)
        {
            var data = await _clientService.PostAsync<ResponseModel<Tp_HotelDetailsModel?>>($"TravelPrologue/GetHotelDetailByHotelID", model);
            return data.Data??new();
        }
    }
}
