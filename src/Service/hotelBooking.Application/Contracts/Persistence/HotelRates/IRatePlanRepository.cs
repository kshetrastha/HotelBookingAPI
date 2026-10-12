using hotelBooking.Application.Features.HotelRates.Queries.GetAllRatePlan;
using hotelBooking.Application.Features.HotelRates.Queries.GetAllRatePlan.Dto;
using hotelBooking.Application.Features.HotelRates.Queries.GetRatePlanDetail.Model;
using hotelBooking.Application.Features.HotelRates.Queries.GetRatePlanDetail;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Application.Features.HotelRates.Command.UpdateRatePlan;
using hotelBooking.Application.Features.HotelRates.Command.UpdateMealPlan;
using hotelBooking.Application.Features.HotelRates.Command.UpdateExtraBed;

namespace hotelBooking.Application.Contracts.Persistence.HotelRates
{
    public interface IRatePlanRepository
    {
        void Create(RatePlan model);
        Task UpdateAsync(RatePlan model);
        Task UpdateRatePlan(UpdateRatePlanCommand model);
        Task UpdateMealPlan(UpdateMealPlanCommand model);
        Task UpdateExtraBedConfig(UpdateExtraBedCommand model);
        Task<List<RatePlanListModel>> GetAll(GetAllRatePlanQuery model);
        Task<RatePlanDetailModel> GetDetail(GetRatePlanDetailQuery model);
    }
}
