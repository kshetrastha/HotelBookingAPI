using Application.Models.Common;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Master.HotelSubChain
{
    public class HotelSubChainPaginationModel
    {
        public HotelSubChainPaginationModel() => PaginationSetting = new PaginationModel();

        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
        [JsonIgnore]
        public List<HotelSubChainDto> HotelSubChainList { get; set; }
    }
}
