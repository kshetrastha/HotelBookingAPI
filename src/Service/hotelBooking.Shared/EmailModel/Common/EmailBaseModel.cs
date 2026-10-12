namespace hotelBooking.Shared.EmailModel.Common
{
    public class EmailBaseModel
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public bool IsAttachEmailAsPdf { get; set; } = false;
    }
}
