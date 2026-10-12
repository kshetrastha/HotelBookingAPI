using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Payment.HotelTransaction;

namespace Application.Interface.SuperAdmin.Payment
{
    public interface ITransactionService : ITransientService
    {
        Task<HotelTransactionPaginationModel> GetAll(HotelTransactionPaginationModel model);
        Task<ResponseModel<string>> UpdateHotelTransaction(StatusTransactionModel model);
    }
}
