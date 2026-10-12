using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Command.UpdateHotelTransaction;
using hotelBooking.Application.Features.Hotel.Queries.BookingList;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelTransaction;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelTransaction.Dto;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;

namespace hotelBooking.Application.Contracts.Persistence.Hotel
{
    public interface IHotelTranscationRepository : IRepositoryBase<HotelTranscation>
    {
        Task<HotelTransactionPaginationModel> GetAll(GetHotelTransactionQuery model);
        Task<List<HotelTransactionDetailDto>> GetAll(BookingListQuery model);
        Task<ResponseModel<string>> Update(UpdateHotelTransactionCommand model);
    }
}
