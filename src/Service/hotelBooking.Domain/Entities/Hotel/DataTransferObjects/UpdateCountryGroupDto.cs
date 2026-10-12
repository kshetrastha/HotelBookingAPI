using hotelBooking.Domain.Entities.Region.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Domain.Entities.Hotel.DataTransferObjects
{
    public class UpdateCountryGroupDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public List<UpdateCountryGroupList> CountryWiseGroup { get; set; }
    }
    public class UpdateCountryGroupList
    {
        public Guid CountryGroupId { get; set; }
        public Guid Id { get; set; }
        public string? CountryName { get; set; }
        public int CountryId { get; set; }
    }
}
