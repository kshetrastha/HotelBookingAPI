using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json.Serialization;
namespace Application.Models.SuperAdmin.Hotel.HotelModel
{
    public class HotelUpdateModel
    {
        public Guid Id { get; set; }
        public string? Name { get; set; } = null!;
        public string? TimeZone { get; set; }
        public int? EstablishedYear { get; set; }
        public int? LastRenovationDate { get; set; }
        public string? Telephone { get; set; } = string.Empty;
        public Guid? HotelChainId { get; set; }
        public Guid? HotelSubChainId { get; set; }
        public bool IsActive { get; set; }
        [JsonIgnore]
        public List<SelectListItem> ParentList { get; set; } = new();
        [JsonIgnore]
        public List<SelectListItem> HotelSubChainList { get; set; } = new();
        public Guid? PropertyId { get; set; }
        public string? Description { get; set; }
        public int Star { get; set; }
        public string? ImportantNotes { get; set; }
        public string? HotelStrength { get; set; }
        public string? Website { get; set; }
        [JsonIgnore]
        public List<SelectListItem> PropertyList { get; set; }
    }
}
