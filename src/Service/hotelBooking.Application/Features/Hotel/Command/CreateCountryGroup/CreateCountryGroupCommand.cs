using hotelBooking.Application.Common.Model;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Hotel.Command.CreateCountryGroup
{
    public class CreateCountryGroupCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; } 
       public ICollection<CountryGroupDto> CountryWiseGroup { get; set; } = new List<CountryGroupDto>();
       public Guid HotelDetailsId { get; set; }
    }
    public class CountryGroupDto
    {
        public int CountryId { get; set; }
        public Guid GroupNameId { get; set; }

    }
}
