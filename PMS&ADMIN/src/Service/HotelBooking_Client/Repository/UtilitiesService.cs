using HotelBooking_Client.Interface;
using HotelBooking_Client.Models.Common;
using HotelBooking_Client.Models.Utilities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HotelBooking_Client.Repository
{
    public class UtilitiesService : IUtilitiesService
    {
        private readonly IClientService _client;

        public UtilitiesService(IClientService client)
        {
            _client = client;
        }

        public async Task<List<AvailableLocationDto>> GetAvailableLocations(string? searchText)
        {
            var data = await _client.GetAsync<ResponseModel<List<AvailableLocationDto>>>($"Utilities/AvailableLocation?SearchKey={searchText}");
            return data.Data;
        }

        public async Task<List<FileDetailModel>> GetFiles(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<List<FileDetailModel>>>($"Media/FileList?TargetId={Id}");
            return data.Data;
        }


        public async Task<List<DropdownModel>> FromPlaceDropdown(string? Keyword)
        {
            var data = await _client.GetAsync<ResponseModel<List<DropdownModel>>>($"TransferSearch/FromPlace?Keyword={Keyword}");
            return data.Data;
        }

        public async Task<List<DropdownModel>> ToPlaceDropdown(Guid From, string? Keyword)
        {
            var data = await _client.GetAsync<ResponseModel<List<DropdownModel>>>($"TransferSearch/ToPlace?From={From}&Keyword={Keyword}");
            return data.Data;
        }

        public List<SelectListItem> Hour(int hour)
        {
            var data = new List<SelectListItem>();
            for (int i = 0; i < 24; i++)
            {
                data.Add(new SelectListItem() { Text = i.ToString(), Value = i.ToString(), Selected = hour == i });
            }
            return data;
        }

        public List<SelectListItem> Mins(int min)
        {
            var data = new List<SelectListItem>();
            for (int i = 0; i < 60; i++)
            {
                data.Add(new SelectListItem() { Text = i.ToString(), Value = i.ToString(), Selected = min == i });
            }
            return data;
        }

        public async Task<List<RegionDropdownModel>> GetCountriesDropdown()
        {
            var data = await _client.GetAsync<ResponseModel<List<RegionDropdownModel>>>($"Region/CountriesList");
            return data.Data;
        }
    }
}
