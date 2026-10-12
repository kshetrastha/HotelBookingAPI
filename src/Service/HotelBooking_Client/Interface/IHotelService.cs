using HotelBooking_Client.Interface.Common;
using HotelBooking_Client.Models.Common;
using HotelBooking_Client.Models.Hotel;
using HotelBooking_Client.Models.Payment.Common;
using HotelBooking_Client.Models.Payment.SenangPayModels;

namespace HotelBooking_Client.Interface
{
    public interface IHotelService : ITransientService
    {
        Task<HotelSearchModel> GetData(HotelSearchModel model);
        Task<HotelDetailSearchDto> GetDetail(HotelDetailSearchModel model);
        Task AddHistory(object model);
        Task<RoomDetailSearchModel> GetDetail(Guid BeddingRoomTypeMatrixId);
        Task<HotelCheckoutModel> RoomConfirmation(HotelCheckoutModel model);
        Task<ResponseModel<string>> CreateBooking(HotelCheckoutModel model);
        Task<ResponseModel<CreateSenangPayModel>> GetPaymentURL(string BookingNumber);
        Task<ResponseModel<string>> CompleteBooking(SenangPayResponseModel model);
        Task<ResponseModel<string>> CompleteFreeBooking(string BookingNumber);
        Task<BookingDetailModel> BookingDetail(string Id);
    }
}
