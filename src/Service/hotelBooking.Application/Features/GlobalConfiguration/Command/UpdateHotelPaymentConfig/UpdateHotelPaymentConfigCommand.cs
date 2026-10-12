using hotelBooking.Application.Common.Model;
using hotelBooking.Shared.Enumerations.GlobalSettingEnumeration;
using MediatR;

namespace hotelBooking.Application.Features.GlobalConfiguration.Command.UpdateHotelPaymentConfig
{
    public class UpdateHotelPaymentConfigCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
        public Guid EBankCodeId { get; set; }
        public Guid HotelDetailsId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string AccountNumber { get; set; }
        public SenangAccountType AccountType { get; set; }
    }
}
