using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.PaymentIntegrations;
using hotelBooking.Shared.CregisModels;
using hotelBooking.Shared.Enumerations;
using MediatR;

namespace hotelBooking.Application.Features.Cregis.Command
{
    public class GenerateAddressCommand : IRequest<ResponseModel<CregisAddressResponse>>
    {
        public string ClientId { get; set; }  = string.Empty;
        public decimal Amount { get; set; }
        public string ChainType { get; set; } = string.Empty;
        public string BookingRef { get; set; } = string.Empty;
        public string Currency { get; set; } = "SGD";
        public CregisBookingSource BookingSource { get; set; } = CregisBookingSource.TpHotel;

    }
    public class GenerateAddressCommandHandler : IRequestHandler<GenerateAddressCommand, ResponseModel<CregisAddressResponse>>
    {
        private readonly ICregisService _cregisService;
        public GenerateAddressCommandHandler(ICregisService cregisService)
        {
            _cregisService = cregisService;
        }
        public async Task<ResponseModel<CregisAddressResponse>> Handle(GenerateAddressCommand request, CancellationToken cancellationToken)
        {
            return await _cregisService.GetAddress(request,cancellationToken);
        }
    }
}
