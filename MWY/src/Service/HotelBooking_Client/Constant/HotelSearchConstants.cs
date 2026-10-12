using HotelBooking_Client.Models.Common;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HotelBooking_Client.Constant
{
    public static class HotelSearchConstants
    {
        public static List<HotelFilterDropdownModel> HotelFilterDropdown =
            new List<HotelFilterDropdownModel>()
            {
                new HotelFilterDropdownModel() { Id = 1, Value = "Top Picks" , ColumnName = "", IsAsc = false},
                new HotelFilterDropdownModel() { Id = 2, Value = "Price (low first)" , ColumnName = "Amount", IsAsc = true },
                new HotelFilterDropdownModel(){ Id = 3, Value = "Price (high first)" , ColumnName = "Amount", IsAsc = false},
                new HotelFilterDropdownModel(){ Id = 4, Value = "Name (a to z)" , ColumnName = "hotel.Name", IsAsc = true},
                new HotelFilterDropdownModel(){ Id = 5, Value = "Name (z to a)" , ColumnName = "hotel.Name", IsAsc = false},
            };

        public static List<SelectListItem> GetHotelFilter(int? Id)
        {
            return HotelFilterDropdown.Select(x => new SelectListItem()
            {
                Text = x.Value,
                Value = x.Id.ToString(),
                Selected = Id == x.Id
            }).ToList();
        }

        public static string GetColumnName(int Id)
        {
           return HotelFilterDropdown.Where(x => x.Id == Id).FirstOrDefault()?.ColumnName ?? string.Empty;
        }

        public static bool GetOrder(int Id)
        {
            return HotelFilterDropdown.Where(x => x.Id == Id).FirstOrDefault()?.IsAsc ?? true;
        }
    }
}
