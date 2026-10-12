namespace Application.Models.SuperAdmin.GlobalSetting.HotelCommission
{
    public class HotelCommissionModel
    {
        public Guid Id { get; set; }
        public Guid HotelDetailsId { get; set; }
        public string HotelName { get; set; }
        public decimal CommissionPercentage { get; set; }
    }
}
