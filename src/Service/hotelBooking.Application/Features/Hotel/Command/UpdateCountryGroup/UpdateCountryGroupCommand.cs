using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Hotel.Command.CreateCountryGroup;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Domain.Entities.Region.DataTransferObjects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Hotel.Command.UpdateCountryGroup
{
    public class UpdateCountryGroupCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
        public Guid HotelDetailsId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public List<UpdateCountryGroupList> CountryWiseGroup { get; set; } = new List<UpdateCountryGroupList>();
    }

    public class UpdateCountryGroupList
    {
        public Guid Id { get; set; } // Id of CountryWiseGroup table.
        public int CountryId { get; set; }
        public bool IsDeleted { get; set; }
    }
}
