using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRoom.RoomNumber;

namespace Application.Interface.SuperAdmin.HotelRoom;

public interface IHotelRoomNumberServices : ITransientService
{
    Task<List<HotelRoomNumberDto>> GetList(Guid RoomTypeId);
    Task<ResponseModel<string>> Update(List<HotelRoomNumberDto> model, Guid RoomTypeId);
}
