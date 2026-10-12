using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetSurChargeList.Model
{
    public class SurChargeDetailModel : SurChargeCreateModel
    {
        public Guid Id { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public string RoomTypeName { get; set; }
        public string SurChargeTypeName { get; set; }
    }
}
