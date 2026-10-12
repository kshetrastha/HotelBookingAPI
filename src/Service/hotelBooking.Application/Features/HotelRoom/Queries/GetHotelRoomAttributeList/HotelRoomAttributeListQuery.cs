using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomAttributeList.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomAttributeList
{
    public class HotelRoomAttributeListQuery :IRequest<ResponseModel<List<HotelRoomAttributeDto>>>
    {
        public Guid BeddingRoomTypeMatrixId { get; set; }    
    }
}
