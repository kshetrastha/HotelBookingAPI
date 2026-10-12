using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.ContactPerson;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Hotel.CountryGroup
{
    public class CountryGroupPaginationModel: PaginationModel
    {
        public CountryGroupPaginationModel() => PaginationSetting = new PaginationModel();
        public PaginationModel PaginationSetting { get; set; }
        public Guid HotelDetailsId { get; set; }

        [JsonIgnore]
        public List<CountryGroupDto> CountryGroupList { get; set; }
    }

    public class CountryGroupDto
    {
        public Guid Id { get; set; }
        public Guid CountryGroupId { get; set; }
        public int CountryId { get; set; }
        public string? GroupName { get; set; }
        public string? CountryName { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public string ActiveClass
        {
            get
            {
                return IsActive ? "success" : "danger";
            }
        }
        public string ActiveText
        {
            get
            {
                return IsActive ? "Active" : "Inactive";
            }
        }
    }
}
