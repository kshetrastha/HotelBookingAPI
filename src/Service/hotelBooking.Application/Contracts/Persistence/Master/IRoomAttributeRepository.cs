using hotelBooking.Application.Features.Master.Command.DeleteRoomAttribute;
using hotelBooking.Application.Features.Master.Queries.GetRoomAttributeDetail;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Application.Features.Master.Queries.GetRoomAttributeList;
using hotelBooking.Application.Features.Master.Queries.GetRoomAttributeList.Dto;

namespace hotelBooking.Application.Contracts.Persistence.Master
{
    public interface IRoomAttributeRepository
    {
        void Create(RoomAttribute model);
        void Update(RoomAttribute model);
        Task<RoomAttributeDto> GetDetails(GetRoomAttributeDetailQuery query);
        Task<int> Delete(DeleteRoomAttributeCommand command);
        Task<RoomAttributePaginationDto> GetListAsync(GetRoomAttributeListQuery request);
    }
}
