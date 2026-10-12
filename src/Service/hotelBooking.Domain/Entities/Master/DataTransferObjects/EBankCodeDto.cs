namespace hotelBooking.Domain.Entities.Master.DataTransferObjects
{
    public   class EBankCodeDto
    {
        public Guid Id { get; set; }
        public string Bank { get; set; }
        public string Code { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
    }
}
