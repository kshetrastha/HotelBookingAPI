using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomAttribute.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomAttribute
{
    public class CreateHotelRoomAttributeCommand : IRequest<ResponseModel<string>>
    {
        public required List<HotelRoomAttributeCreateModal> RoomAttributeList {  get; set; }  = new List<HotelRoomAttributeCreateModal>();   
    }
}
