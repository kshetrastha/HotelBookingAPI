using hotelBooking.Application.Common.Model;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Hotel.Command.DeleteHotelContactPerson
{
    public class DeleteHotelContactPersonCommand : IRequest<ResponseModel<string>>
    {
        public required Guid Id { get; set; }
    }
}
