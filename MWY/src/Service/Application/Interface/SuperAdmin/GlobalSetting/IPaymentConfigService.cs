using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.GlobalSetting.PaymentConfig;

namespace Application.Interface.SuperAdmin.GlobalSetting
{
    public interface IPaymentConfigService : ITransientService
    {
        Task<PaymentConfigPaginationModel> GetList(PaymentConfigPaginationModel model);
        Task<ResponseModel<string>> Create(PaymentConfigCreateModel model);
        Task<ResponseModel<string>> Update(PaymentConfigUpdateModel model);
        Task<SenangPayConfigDto> GetDetail(Guid Id);
        Task<PaymentConfigUpdateModel> Detail(Guid Id);
    }
}
