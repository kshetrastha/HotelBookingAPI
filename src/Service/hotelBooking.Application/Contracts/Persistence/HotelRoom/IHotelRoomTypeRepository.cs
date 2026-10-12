using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomType.Dto;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomType;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomTypeDetail;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomTypeList;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.HotelRoom.Queries.GetSelectedRoomType;
using hotelBooking.Application.Features.HotelRoom.Queries.GetRoomBeddingList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetHotelRoomTypeList;

namespace hotelBooking.Application.Contracts.Persistence.HotelRoom
{
    public interface IHotelRoomTypeRepository
    {
        void Create(HotelRoomType model);
        void Update(HotelRoomType model);
        Task AddUpdateBasedOnCondition(IEnumerable<HotelRoomType> model);
        Task AddUpdateBasedOnCondition(HotelRoomType model);
        Task<List<HotelRoomType>> GetNewData(Guid hotelId);
        Task<List<HotelRoomTypeDetailDto>> GetList(GetHotelRoomTypeListQuery query);
        Task<HotelRoomTypePaginationDto> GetListAsync(GetHotelRoomTypeQuery model);
        Task<HotelRoomTypeDto> GetDetails(GetHotelRoomTypeDetailQuery query);
        Task<List<ParentDropdownModel>> GetSelected(GetSelectedRoomTypeQuery model);
        Task<List<BasicRoomConfiguration>> GetBasicList(Guid hotelId);
        Task<bool> UpdateProvided(List<BasicRoomConfiguration> model);
        Task<List<ParentDropdownModel>> GetDropdown(GetHotelRoomTypeDropdownQuery query);

    }
}
