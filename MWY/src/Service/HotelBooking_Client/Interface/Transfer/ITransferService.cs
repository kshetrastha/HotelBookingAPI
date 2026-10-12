using HotelBooking_Client.Interface.Common;
using HotelBooking_Client.Models.Common;
using HotelBooking_Client.Models.Payment.SenangPayModels;
using HotelBooking_Client.Models.Transfer;

namespace HotelBooking_Client.Interface.Transfer;

public interface ITransferService : ITransientService
{
    Task<TransferPaginationModel> GetList(TransferPaginationModel model);
    Task<TransferDetailModel> GetDetail(TransferDetailSearchModel model);
    Task<TransferListModel> Detail(Guid Id);
    Task<ResponseModel<string>> CreateBooking(TransferCheckoutModel model);
    Task<ResponseModel<CreateSenangPayModel>> GetPaymentURL(string BookingNumber);
    Task<ResponseModel<string>> CompleteBooking(SenangPayResponseModel model);
    Task<TransferBookingDetailModel> BookingDetail(string Id);

    Task<TransferPriceRange> Price(TransferPriceSearchModel model);
}

