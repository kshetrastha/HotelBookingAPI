using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.SelfBooking;

namespace Application.Interface.SuperAdmin.Hotel
{
    public interface ISelfBookingService : ITransientService
    {
        Task<HotelDetailSearchModel> GetDetail(BasicHotelSearchModel model);
        Task<ResponseModel<string>> CreateBooking(SelfBookingCheckoutModel model);
    }
}
