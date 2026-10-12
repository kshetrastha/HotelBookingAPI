using HotelBooking_Client.Interface.Common;
using HotelBooking_Client.Models.Payment.SenangPayModels;

namespace HotelBooking_Client.Interface.PaymentIntegration
{
    public interface ISenangPayService : ITransientService
    {
        Task<SenangPayResponseModel> CreatePayment(CreateSenangPayModel model);
        Task<string> GetPaymentURL(CreateSenangPayModel model);
        Task<string> GetHash(CreateSenangPayModel model);
    }
}
