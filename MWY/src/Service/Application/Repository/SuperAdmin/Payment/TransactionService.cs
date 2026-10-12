using Application.Interface;
using Application.Interface.SuperAdmin.Payment;
using Application.Models.Common;
using Application.Models.SuperAdmin.Payment.HotelTransaction;

namespace Application.Repository.SuperAdmin.Payment
{
    public class TransactionService : ITransactionService
    {
        private readonly IClientService _client;

        public TransactionService(IClientService client)
        {
            _client = client;
        }

        public async Task<HotelTransactionPaginationModel> GetAll(HotelTransactionPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<HotelTransactionPaginationModel>>("Transactions/Hotel", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }

        public async Task<ResponseModel<string>> UpdateHotelTransaction(StatusTransactionModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Hotel/UpdatePaymentStatus", new { BookingNumber = model.BookingNumber, PaymentStatus = model.Status });
            return data;
        }
    }
}
