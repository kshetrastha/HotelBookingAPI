using hotelBooking.Application.Features.HotelRates.Queries.GetHotelCancellation.Model;
using hotelBooking.Application.Features.HotelRates.Queries.GetHotelCancellation;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Application.Features.HotelRates.Queries.GetCancellationDetail;
using hotelBooking.Application.Features.HotelRates.Command.DeleteCancellation;
using hotelBooking.Application.Features.HotelRates.Command.UpdateCancellationList;
using hotelBooking.Application.Features.HotelRates.Queries.GetCancellationListDetail;
using hotelBooking.Application.Features.HotelRates.Queries.CheckCancellationPolicy;

namespace hotelBooking.Application.Contracts.Persistence.HotelRates
{
    public interface IHotelCancellationRepository
    {
        void Create(HotelCancellation model);
        void Update(HotelCancellation model);
        Task<List<HotelCancellationDetailModel>> GetList(GetHotelCancellationQuery request);
        Task<HotelCancellationDetailModel> GetDetail(GetCancellationDetailQuery request);
        Task<HotelCancellationDetailModel> CheckPolicy(CheckCancellationPolicyQuery request);
        Task<List<HotelCancellationDetailModel>> GetListDetail(GetCancellationListDetailQuery request);
        Task<int> Delete(DeleteCancellationCommand model);
        Task UpdateList(UpdateCancellationListCommand request);
    }
}
