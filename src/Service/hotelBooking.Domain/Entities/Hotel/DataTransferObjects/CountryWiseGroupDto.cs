using hotelBooking.Domain.Common.CommonDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Domain.Entities.Hotel.DataTransferObjects
{
    public class CountryWiseGroupDto
    {
        public Guid Id { get; set; }
        public Guid CountryGroupId { get; set; }
        public int CountryId { get; set; }
        public string? GroupName { get; set; }
        public string? CountryName { get; set; } 
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
    }
    public class CountryGroupDetail : CountryWiseGroupDto
    {
    }
}
