using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Cregis.Command;
using hotelBooking.Shared.CregisModels;

namespace hotelBooking.Application.Contracts.Infrastructure.PaymentIntegrations
{
    public interface ICregisService
    {
        Task<ResponseModel<CregisAddressResponse>> GetAddress(GenerateAddressCommand command, CancellationToken ct);
    }
}
