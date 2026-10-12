using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Application.Models.SuperAdmin.Hotel.HotelModel
{
    public class HotelCreateModel 
    {
        public List<SelectListItem> ParentHoteList { get; set; } = new();
        public List<SelectListItem> HotelSubChainList { get; set; } = new();
        public string? Name { get; set; } = null!;
        public string? TimeZone { get; set; }
        public int? EstablishedYear { get; set; }
        public int? LastRenovationDate { get; set; }
        public string? Telephone { get; set; } = string.Empty;
        public Guid? HotelChainId { get; set; }
        public Guid? HotelSubChainId { get; set; }
        public Guid? PropertyId { get; set; }
        public string? Description { get; set; }
        public int? Star {  get; set; }
        public string? ImportantNotes { get; set; }
        public string? HotelStrength { get; set; }
        public string? Website { get; set; }
        public List<SelectListItem> PropertyList { get; set; }

    }
}
