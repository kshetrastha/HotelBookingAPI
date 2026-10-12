using Application.Models.Common;

namespace Application.Models.SuperAdmin.Hotel.CountryGroup
{
    public class UpdateCountryGroupDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public List<UpdateCountryWiseGroup> CountryWiseGroup { get; set; } = new List<UpdateCountryWiseGroup>();
        public IEnumerable<RegionDropdownModel> CountryList { get; set; }
        public List<int> CountryId { get; set; }
        public Guid HotelDetailsId { get; set; }
    }

    public class UpdateCountryWiseGroup
    {
        public Guid Id { get; set; } // Id of CountryWiseGroup table.
        public string? CountryName { get; set; }
        public int CountryId { get; set; }
        public bool IsDeleted { get; set; }

    }

}
