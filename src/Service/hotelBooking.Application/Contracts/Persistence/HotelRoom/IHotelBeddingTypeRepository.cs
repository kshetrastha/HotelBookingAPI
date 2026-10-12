using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelBeddingTypeList;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelBeddingList;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelBeddingTypeList.Dto;
using MediatR;
using hotelBooking.Application.Features.Master.Queries.GetAllBedding;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.HotelRoom
{
    public interface IHotelBeddingTypeRepository
    {
        void Create(HotelBeddingType model);
        void Update(HotelBeddingType model);
        Task AddUpdateBasedOnCondition(IEnumerable<HotelBeddingType> model);
        Task<List<HotelBeddingType>> GetNewData(GetHotelBeddingListQuery query);
        Task<List<HotelBeddingTypeDto>> GetNewData(GetAllBeddingQuery query);
        Task<List<HotelBeddingTypeDto>> GetBeddings(GetHotelBeddingListQuery model);
        Task<HotelBeddingTypePaginationDto> GetListAsync(GetHotelBeddingTypeListQuery model);
    }
}
