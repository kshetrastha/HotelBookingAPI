using hotelBooking.Application.Features.Master.Command.DeleteRoomPhoto;
using hotelBooking.Application.Features.Master.Queries.GetRoomPhotoDetails;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using hotelBooking.Application.Features.Master.Queries.GetRoomPhotoList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetRoomPhotoList;
using hotelBooking.Application.Features.Master.Queries.GetAllRoomPhoto.Model;
using hotelBooking.Application.Features.Master.Queries.GetAllRoomPhoto;

namespace hotelBooking.Application.Contracts.Persistence.Master
{
    public interface IRoomPhotoRepository
    {
        void Create(RoomPhoto model);
        void Update(RoomPhoto model);
        Task<int> Delete(DeleteRoomPhotoCommand model);
        Task<RoomPhotoPaginationDto> GetListAsync(GetRoomPhotoListQuery model);
        Task<RoomPhotoDto> GetDetail(GetRoomPhotoDetailQuery model);
        Task<List<BasicRoomPhotoDto>> GetAllAsync(GetAllRoomPhotoQuery model);

    }
}
