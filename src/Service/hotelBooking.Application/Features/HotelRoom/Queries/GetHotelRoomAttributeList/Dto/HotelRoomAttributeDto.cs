using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomAttributeList.Dto
{
    public class HotelRoomAttributeDto
    {
        public Guid Id { get; set; }
        public Guid RoomAttributeId { get; set; }
        public Guid BeddingRoomTypeMatrixId { get; set; }
        public string? Name { get; set; }
        public bool IsProvided { get; set; }

    }
   
}
