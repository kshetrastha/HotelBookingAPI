using Application.Models.Common;
using Application.Models.SuperAdmin.Master.PhotoCategory;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Hotel.HotelModel
{
    public class HotelDetailPaginationModel
    {
        public HotelDetailPaginationModel() => PaginationSetting = new PaginationModel()
        {
            PageSize = 12
        };

        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
        public bool IsParent { get; set; } = false;
        [JsonIgnore]
        public List<HotelDetailDto> HotelList { get; set; }
    }
}
