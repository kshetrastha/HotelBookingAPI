using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Shared.Enumerations.GlobalSettingEnumeration;

namespace hotelBooking.Application.Features.GlobalConfiguration.Queries.GetAllPaymentConfig.Dto
{
    public class PaymentConfigPaginationModel : PaginationModel
    {
        public PaymentConfigPaginationModel(PaginationSetting setting)
        {
            PaginationSetting = setting;
            DataList = new List<SenangPayConfigDto>();
        }
        public List<SenangPayConfigDto> DataList { get; set; }
    }
    public class SenangPayConfigDto
    {
        public Guid Id { get; set; }
        public string HotelName { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string AccountNumber { get; set; }
        public SenangAccountType AccountType { get; set; }
        public Guid EBankCodeId { get; set; }
        public Guid HotelDetailsId { get; set; }
    }
}
