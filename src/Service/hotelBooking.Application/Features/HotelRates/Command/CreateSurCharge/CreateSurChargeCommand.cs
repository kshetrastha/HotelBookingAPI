using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.HotelRates.Command.CreateSurCharge
{
    public class CreateSurChargeCommand : SurChargeCreateModel, IRequest<ResponseModel<string>>
    {
        public List<Guid> HotelRoomTypeIds { get; set; }
    }
}
