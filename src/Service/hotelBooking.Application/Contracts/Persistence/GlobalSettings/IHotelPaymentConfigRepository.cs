using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.GlobalConfiguration.Queries.GetAllPaymentConfig;
using hotelBooking.Application.Features.GlobalConfiguration.Queries.GetAllPaymentConfig.Dto;
using hotelBooking.Domain.Entities.GlobalSettings.DatabaseModel;
using hotelBooking.Shared.PaymentModel.SenangPayModels;

namespace hotelBooking.Application.Contracts.Persistence.GlobalSettings
{
    public interface IHotelPaymentConfigRepository : IRepositoryBase<HotelPaymentConfig>
    {
        Task<PaymentConfigPaginationModel> GetAll(GetAllPaymentConfigQuery query);
        Task<SenangBankingDetail> GetDetail(Guid HotelDetailsId);
    }
}
