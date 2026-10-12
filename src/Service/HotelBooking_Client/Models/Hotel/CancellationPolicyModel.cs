using HotelBooking_Client.Enum;
namespace HotelBooking_Client.Models.Hotel
{
    public class CancellationPolicyModel
    {
        public Guid CancellationId { get; set; }
        public int NoticeValue { get; set; }
        public int NoticeType { get; set; } //==> days or hours
        public string NoticeTypeText
        {
            get
            {
                return ((CancellationNoticeType)NoticeType).ToString();
            }
        }
        public int PenaltyType { get; set; }
        public int? NumberOfNight { get; set; }
        public double? PenaltyAmount { get; set; }
        public bool IsAmountPercentage { get; set; }
        public string SelectedDays { get; set; }
        public int Priority { get; set; }
    }
}
