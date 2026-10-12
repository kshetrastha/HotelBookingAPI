using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.HotelRates.Command.UpdateSurCharge
{
    public class UpdateSurChargeCommand: SurChargeCreateModel, IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
        public Guid HotelRoomTypeId { get; set; }
    }
}
