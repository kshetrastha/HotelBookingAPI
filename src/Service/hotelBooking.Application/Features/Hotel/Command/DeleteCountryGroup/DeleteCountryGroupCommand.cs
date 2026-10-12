using hotelBooking.Application.Common.Model;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Hotel.Command.DeleteCountryGroup
{
    public class DeleteCountryGroupCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }

        public List<int> CountryId { get; set; }

        public List<DeleteCountryGroupList> CountryWiseGroup { get; set; } = new List<DeleteCountryGroupList>();
    }

    public class DeleteCountryGroupList
    {
        public Guid Id { get; set; }
        public int CountryId { get; set; }
    }
}
