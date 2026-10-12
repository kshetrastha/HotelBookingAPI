using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.Common;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Interface.SuperAdmin.Hotel.Common
{
    public interface IHotelUtilitiesService : ITransientService
    {
        Task<List<SelectListItem>> GetHotelDropdown(string keyword);
        Task<List<SelectListItem>> GetHotelChainDropdown(string keyword);
        Task<List<SelectListItem>> GetHotelSubChainDropdown(string keyword);
        Task<List<SelectListItem>> GetEBankDropdown(string keyword);
        //Task<List<Select2DropdownModel>> GetHotelSelect2(Guid currentHotelId, string keyword, Guid? hotelId);
        Task<List<SelectListItem>> GetPropertyDropdown();
        Task<List<HotelDropdownModel>> GetHotelDropdownModel(string? keyword);
    }
}
