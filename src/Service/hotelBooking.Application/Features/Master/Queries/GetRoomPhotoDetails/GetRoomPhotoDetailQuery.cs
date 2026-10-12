using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Queries.GetRoomPhotoDetails
{
    public class GetRoomPhotoDetailQuery: IRequest<ResponseModel<RoomPhotoDto>>
    {
        public Guid Id { get; set; }

    }
}
