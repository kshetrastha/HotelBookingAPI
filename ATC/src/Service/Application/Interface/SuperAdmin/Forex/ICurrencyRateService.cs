using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Forex;

namespace Application.Interface.SuperAdmin.Forex
{
    public interface ICurrencyRateService : ITransientService
    {
        Task<CurrencyRatePaginationModel> GetAll(CurrencyRatePaginationModel model);
        Task<ResponseModel<string>> Create(CurrencyRateDto model);
        Task<ResponseModel<string>> Update(UpdateCurrencyRateDto model);
        Task<CurrencyRateListModel> GetById(Guid Id);
    }
}
