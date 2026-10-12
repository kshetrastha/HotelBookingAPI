using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Master.Queries.GetPropertiesList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetRoomPhotoList.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Queries.GetRoomPhotoList
{
    public class GetRoomPhotoListQuery : PaginationModel, IRequest<ResponseModel<RoomPhotoPaginationDto>>
    {
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
    }
}
