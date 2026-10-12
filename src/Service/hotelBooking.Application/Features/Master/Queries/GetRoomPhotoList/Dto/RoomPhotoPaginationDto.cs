using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Queries.GetRoomPhotoList.Dto
{
    public class RoomPhotoPaginationDto: PaginationModel
    {
        public RoomPhotoPaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            RoomPhotoList = new List<RoomPhotoDto>();
        }
        public List<RoomPhotoDto> RoomPhotoList { get; set; }
    }
}
