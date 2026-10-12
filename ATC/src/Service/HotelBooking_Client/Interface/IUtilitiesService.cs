using HotelBooking_Client.Interface.Common;
using HotelBooking_Client.Models.Common;
using HotelBooking_Client.Models.Utilities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HotelBooking_Client.Interface
{
    public interface IUtilitiesService : ITransientService
    {
        Task<List<AvailableLocationDto>> GetAvailableLocations(string? searchText);
        Task<List<FileDetailModel>> GetFiles(Guid Id);

        Task<List<DropdownModel>> FromPlaceDropdown(string? Keyword);
        Task<List<DropdownModel>> ToPlaceDropdown(Guid From, string? Keyword);

        List<SelectListItem> Hour(int hour);
        List<SelectListItem> Mins(int min);

        Task<List<RegionDropdownModel>> GetCountriesDropdown();
    }
}
