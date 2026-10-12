namespace Application.Models.SuperAdmin.HotelRate.Surcharge
{
    public class UpdateSurchargeListUpdateModel
    {
        public List<Guid> Ids { get; set; }
        public List<Guid> HotelRoomTypeIds { get; set; }
        public string Name { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string SelectedDays { get; set; }
        public Guid SurChargeTypeId { get; set; }
        public double? Amount { get; set; }
        public bool IsAmountPercentage { get; set; }
        public Guid RatePlanId { get; set; }
        public bool IsChild { get; set; }
        public int ChargeFor { get; set; }
    }
}
