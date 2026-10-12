using Application.Models.Common;

namespace Application.Models.SuperAdmin.Hotel.CountryGroup
{
    public class CountryGroupCreateModel 
    {
        public Guid Id { get; set; }
        public  string Name { get; set; }
        public string? Description { get; set; }
        public ICollection<CountryWiseGroupDto> CountryWiseGroup { get; set; } = new List<CountryWiseGroupDto>();   
        public List<int> CountryId { get; set; } = new List<int>();
        public IEnumerable<RegionDropdownModel> CountryList { get; set; }
        public Guid HotelDetailsId { get; set; }
    }

    public class CountryWiseGroupDto
    {
        public int CountryId { get; set; }
        public Guid GroupNameId { get; set; }
    }
}
