using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomAttributeList;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomAttributeList.Dto;
using hotelBooking.Application.Features.HotelRoom.Queries.RoomAmenitiesList;
using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Contracts.Persistence.HotelRoom
{
    public interface IHotelRoomAttributeRepository
    {
        void Create(BeddingRoomTypeAttribute model);
        void Update(BeddingRoomTypeAttribute model);
        Task AddUpdateBasedOnCondition(IEnumerable<BeddingRoomTypeAttribute> model);
        Task<List<HotelRoomAttributeDto>> GetList(HotelRoomAttributeListQuery query);

    }
}
