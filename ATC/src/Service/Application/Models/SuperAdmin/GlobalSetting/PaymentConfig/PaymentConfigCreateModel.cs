using Application.Enum;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Models.SuperAdmin.GlobalSetting.PaymentConfig
{
    public class PaymentConfigCreateModel
    {
        public Guid EBankCodeId { get; set; } = new Guid();
        public Guid HotelDetailsId { get; set; } = new Guid();
        public string Name { get; set; }
        public string Email { get; set; }
        public string AccountNumber { get; set; }
        public SenangAccountType AccountType { get; set; }
        public List<SelectListItem> HoteList { get; set; } = new();
        public List<SelectListItem> EBankList { get; set; } = new();
    }
}
