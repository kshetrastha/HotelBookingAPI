using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using hotelBooking.Application.Features.HotelRates.Queries.GetSurChargeList.Model;
using hotelBooking.Application.Features.HotelRates.Queries.GetSurChargeList;
using hotelBooking.Application.Features.HotelRates.Queries.GetSurChargeDetail;
using hotelBooking.Application.Features.HotelRates.Command.DeleteSurcharge;
using hotelBooking.Application.Features.HotelRates.Queries.GetSurchargeListDetail;
using hotelBooking.Application.Features.HotelRates.Command.UpdateCancellationList;
using hotelBooking.Application.Features.HotelRates.Command.UpdateSurchargeList;

namespace hotelBooking.Application.Contracts.Persistence.HotelRates
{
    public interface ISurChargeRepository 
    {
        void Create(SurCharge model);
        void Update(SurCharge model);
        Task<List<SurChargeDetailModel>> GetList(GetSurChargeListQuery request);
        Task<SurChargeDetailModel> GetDetail(GetSurChargeDetailQuery request);
        Task<int> Delete(DeleteSurchargeCommand model);
        Task<List<SurChargeDetailModel>> GetListDetail(GetSurchargeListDetailQuery request);
        Task UpdateList(UpdateSurchargeListCommand request);

    }
}
