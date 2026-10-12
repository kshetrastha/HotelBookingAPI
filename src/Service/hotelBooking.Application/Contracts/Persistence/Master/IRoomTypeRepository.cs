using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Application.Features.Master.Queries.GetMasterRoomTypeList;
using hotelBooking.Application.Features.Master.Queries.GetMasterRoomTypeList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetMasterRoomTypeDetail;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Application.Features.Master.Command.DeleteMasterRoomType;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.Master.Queries.GetRoomTypeDropdown;
namespace hotelBooking.Application.Contracts.Persistence.Master
{
    public interface IRoomTypeRepository
    {
        void Create(RoomType model); 
        void Update(RoomType model);
        Task<int> DeleteRoomType(DeleteMasterRoomTypeCommand command);
        Task<RoomTypeDto> GetDetails(GetMasterRoomTypeDetailQuery query);
        Task<List<ParentDropdownModel>> GetDropdown(GetRoomTypeDropdownQuery query);
        Task<RoomTypePaginationDto> GetListAsync(GetMasterRoomTypeListQuery model);
    }
}
