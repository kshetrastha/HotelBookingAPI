using Application.Enum;

namespace Application.Models.SuperAdmin.GlobalSetting.PaymentConfig
{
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
