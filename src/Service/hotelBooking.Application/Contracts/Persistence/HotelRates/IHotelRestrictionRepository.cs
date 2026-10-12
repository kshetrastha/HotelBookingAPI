using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRates.Command.UpdateRestrictionList;
using hotelBooking.Application.Features.HotelRates.Queries.GetRestrictionDetail;
using hotelBooking.Application.Features.HotelRates.Queries.GetRestrictionListDetail;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;
using hotelBooking.Application.Features.HotelRates.Queries.GetHotelRestriction;
using hotelBooking.Application.Features.HotelRates.Command.DeleteCancellation;
using hotelBooking.Application.Features.HotelRates.Command.DeleteHotelRestriction;

namespace hotelBooking.Application.Contracts.Persistence.HotelRates
{
    public interface IHotelRestrictionRepository : IRepositoryBase<HotelRestriction>
    {
        Task<List<HotelRestrictionDetailModel>> GetList(GetHotelRestrictionQuery request);
        Task<HotelRestrictionDetailModel> GetDetail(GetRestrictionDetailQuery request);
        Task<List<HotelRestrictionDetailModel>> GetListDetail(GetRestrictionListDetailQuery request);
        Task UpdateList(UpdateRestrictionListCommand request);
        Task<int> Delete(DeleteHotelRestrictionCommand model);
    }
}
