using System.ComponentModel.DataAnnotations;

namespace Application.Models.SuperAdmin.Hotel.HotelPayment
{
    public class HotelPaymentConfigModel
    {
        public Guid Id { get; set; }
        public Guid HotelDetailsId { get; set; }
        [Required(ErrorMessage ="Merchant Id is required.")]
        public string SenangPayMerchantId { get; set; }
    }
}
