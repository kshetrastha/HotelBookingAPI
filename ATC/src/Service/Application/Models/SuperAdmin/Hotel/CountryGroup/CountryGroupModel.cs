using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Common;

namespace Application.Models.SuperAdmin.Hotel.CountryGroup
{
    public class CountryGroupModel
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public List<UpdateCountryGroupList> CountryWiseGroup { get; set; } = new List<UpdateCountryGroupList>();    
        public IEnumerable<RegionDropdownModel> CountryList { get; set; }
        public List<int> CountryId { get; set; }
        public Guid HotelDetailsId { get; set; }

    }

    public class UpdateCountryGroupList
    {
        public Guid CountryGroupId { get; set; }
        public Guid Id { get; set; }
        public string? CountryName { get; set; }
        public int CountryId { get; set; }
    }
}
