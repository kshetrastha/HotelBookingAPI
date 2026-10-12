using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRates.Command.TopUpAllotment;
using hotelBooking.Application.Features.HotelRates.Command.UpdateAllotment;
using hotelBooking.Application.Features.HotelRates.Queries.GetAllAllotment;
using hotelBooking.Application.Features.HotelRates.Queries.GetAllAllotment.Model;
using hotelBooking.Application.Features.HotelRates.Queries.GetRateAllotment;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;

namespace hotelBooking.Application.Contracts.Persistence.HotelRates
{
    public interface IAllotmentRepository : IRepositoryBase<Allotment>
    {
        Task AddUpdateBasedOnCondition(Allotment model);
        Task UpdateAllotment(UpdateAllotmentCommand model);
        Task<List<AllotmentDetailModel>> GetDetail(GetRatePlanAllotmentQuery model);
        Task<List<FrontDeskAllotmentModel>> GetDetail(RateAllotmentQuery model);
        Task TopUpAllotment(TopUpAllotmentCommand model);
    }
}
