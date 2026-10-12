using hotelBooking.Application.Features.HotelRates.Command.DeleteChargeables;
using hotelBooking.Application.Features.HotelRates.Queries.GetChargeableDetail;
using hotelBooking.Application.Features.HotelRates.Queries.GetChargeableDetail.Model;
using hotelBooking.Application.Features.HotelRates.Queries.GetChargeableList;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.HotelRates
{
    public interface IChargeablesRepository
    {
        void Create(Chargeables model);
        void Update(Chargeables model);
        void UpdateDetail(Chargeables model);
        Task<List<ChargeablesDto>> GetList(GetChargeableListQuery query);
        Task<ChargeableDetailModel> GetDetail(GetChargeableDetailQuery query);
        Task<int> Delete(DeleteChargeablesCommand model);
    }
}
