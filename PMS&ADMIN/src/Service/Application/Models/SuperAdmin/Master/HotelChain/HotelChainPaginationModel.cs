using Application.Models.Common;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Master.HotelChain
{
    public class HotelChainPaginationModel
    {
        public HotelChainPaginationModel() => PaginationSetting = new PaginationModel();

        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
        [JsonIgnore]
        public List<HotelChainDto> HotelChainList { get; set; }
    }
}
