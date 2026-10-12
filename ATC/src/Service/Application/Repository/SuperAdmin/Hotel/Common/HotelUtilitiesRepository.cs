using Application.Interface;
using Application.Interface.SuperAdmin.Hotel.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.Common;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Repository.SuperAdmin.Hotel.Common
{
    public class HotelUtilitiesRepository : IHotelUtilitiesService
    {
        private readonly IClientService _client;

        public HotelUtilitiesRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<List<SelectListItem>> GetHotelChainDropdown(string keyword)
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelDropdownWithSelection>>>($"Hotel/GetHotelChainDropdown?Keyword={keyword}");
            var selectListItem = data.Data.Select(x => new SelectListItem() { Value = x.Id.ToString(), Text = x.Name.ToString(), Selected = x.IsSelected }).ToList();
            return selectListItem;
        }

        public async Task<List<HotelDropdownModel>> GetHotelDropdownModel(string? keyword)
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelDropdownModel>>>($"Hotel/GetHotelDropdown?Keyword={keyword}");
            return data.Data;
        }

        public async Task<List<SelectListItem>> GetHotelDropdown(string keyword)
        {
            var data = await GetHotelDropdownModel(keyword);
            var selectListItem = data.Select(x => new SelectListItem() { Value = x.Id.ToString(), Text = x.Name.ToString() }).ToList();
            selectListItem.Insert(0, new SelectListItem() { Value = new Guid().ToString(), Text = "Select Hotel" });
            return selectListItem;
        }

        public async Task<List<SelectListItem>> GetHotelSubChainDropdown(string keyword)
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelDropdownModel>>>($"Hotel/GetHotelSubChainDropdown?Keyword={keyword}");
            var selectListItem = data.Data.Select(x => new SelectListItem() { Value = x.Id.ToString(), Text = x.Name.ToString() }).ToList();
            selectListItem.Insert(0, new SelectListItem() { Value = new Guid().ToString(), Text = "Select Hotel sub chain" });
            return selectListItem;
        }

        public async Task<List<SelectListItem>> GetEBankDropdown(string keyword)
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelDropdownModel>>>($"Master/EBank/GetDropdown?Keyword={keyword}");
            var selectListItem = data.Data.Select(x => new SelectListItem() { Value = x.Id.ToString(), Text = x.Name.ToString() }).ToList();
            selectListItem.Insert(0, new SelectListItem() { Value = new Guid().ToString(), Text = "Select EBank" });
            return selectListItem;
        }
        //public async Task<List<Select2DropdownModel>> GetHotelSelect2(Guid currentHotelId, string keyword, Guid? hotelId)
        //{
        //    var data = await _client.GetAsync<ResponseModel<List<HotelDropdownModel>>>($"Hotel/GetHotelDropdown?CurrentHotelId={currentHotelId}&" +
        //        $"Keyword={keyword}&HotelId={hotelId}");
        //    return data.Data.Select(x => new Select2DropdownModel { Id = x.Id, Text = x.Name }).ToList();
        //}

        public async Task<List<SelectListItem>> GetPropertyDropdown()
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelDropdownModel>>>("Master/Property/GetDropdown");
            var selectListItem = data.Data.Select(x => new SelectListItem() { Value = x.Id.ToString(), Text = x.Name.ToString() }).ToList();
            selectListItem.Insert(0, new SelectListItem() { Value = new Guid().ToString(), Text = "Select Property" });
            return selectListItem;
        }


    }
}
