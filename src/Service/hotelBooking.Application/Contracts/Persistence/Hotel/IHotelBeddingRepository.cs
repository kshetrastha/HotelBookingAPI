using hotelBooking.Application.Features.HotelRoom.Queries.GetRoomBeddingList.Dto;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.Hotel
{
    public interface IHotelBeddingRepository 
    {
        Task<List<HotelBeddingType>> GetNewData(Guid? roomTypeId);
        Task<List<HotelBeddings>> GetNewData(Guid hotelId);
        Task AddUpdateBasedOnCondition(IEnumerable<HotelBeddings> model);
        Task<List<BasicRoomConfiguration>> GetBasicList(Guid hotelId);
        Task<bool> UpdateProvided(List<BasicRoomConfiguration> model);
    }
}
