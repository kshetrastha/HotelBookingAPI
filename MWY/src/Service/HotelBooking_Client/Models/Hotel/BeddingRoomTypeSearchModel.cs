using HotelBooking_Client.Enum;
using HotelBooking_Client.ServiceExtension.DataTypeExtension;

namespace HotelBooking_Client.Models.Hotel
{
    public class BeddingRoomTypeSearchModel
    {
        public Guid Id { get; set; }
        public double Amount { get; set; }
        public string Currency { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Guid HotelDetailsId { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public string FileURL { get; set; }
        public string ContentType { get; set; }
        public List<FacilitiesSearchModel> Facilities { get; set; }
        public List<RateList> Rates { get; set; }
    }

    public class RateList
    {
        public Guid RateplanId { get; set; }
        public double Amount { get; set; }
        public double DisplayAmount { get; set; }
        public int MaxAdultOccupancy { get; set; }
        public int MaxChildOccupancy { get; set; }
        public List<CancellationPolicyModel> CancellationList { get; set; }

        public List<string>? DisplayCancellation(DateOnly CheckIndate)
        {
            List<string>? cancellationList = new();
            if (CancellationList != null && CancellationList.Any())
            {
                foreach (var cancellation in CancellationList)
                {
                    if ((int)CancellationNoticeType.Hours == cancellation.NoticeType)
                        cancellationList.Add(HandleHourCancellation(cancellation, CheckIndate));
                    else
                        cancellationList.Add(HandleDayCancellation(cancellation, CheckIndate));
                }
            }
            else
                cancellationList.Add($"Free Cancellation.");
            return cancellationList.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
        }

        public string HandleDayCancellation(CancellationPolicyModel cancellation, DateOnly CheckIndate)
        {
            var date = CheckIndate.AddDays(-cancellation.NoticeValue);
            var cancellationType = (CancellationPenalityType)cancellation.PenaltyType;

            if (cancellation.PenaltyAmount > 0)
            {
                switch (cancellationType)
                {
                    case CancellationPenalityType.FulldurationPenalty:
                        return $"Full duration penalty after {date.DDMMYYYYFormat()}";
                    case CancellationPenalityType.NightPenalty:
                        return $"{cancellation.NoticeValue} Night penalty after {date.DDMMYYYYFormat()}.";
                    case CancellationPenalityType.AmountPenalty:
                        var textDesc = cancellation.IsAmountPercentage ? $"{cancellation.PenaltyAmount}% of Total Amount" : $"{cancellation.PenaltyAmount}";
                        return $"{textDesc} penalty after {date.DDMMYYYYFormat()}.";
                    default:
                        return "";
                }
            }
            else
                return date >= DateOnly.FromDateTime(DateTime.Now) ? $"Free Cancellation before {date.DDMMYYYYFormat()}." : "";
        }

        public string HandleHourCancellation(CancellationPolicyModel cancellation, DateOnly CheckIndate)
        {
            var date = CheckIndate.AddDays(-cancellation.NoticeValue);
            var cancellationType = (CancellationPenalityType)cancellation.PenaltyType;
            var hourValue = $"{cancellation.NoticeValue} {cancellation.NoticeTypeText}";
            if (cancellation.PenaltyAmount > 0)
            {
                switch (cancellationType)
                {
                    case CancellationPenalityType.FulldurationPenalty:
                        return $"Full duration penalty before {hourValue} of checkin date.";
                    case CancellationPenalityType.NightPenalty:
                        return $"{cancellation.NoticeValue} Night penalty before {hourValue} of checkin date.";
                    case CancellationPenalityType.AmountPenalty:
                        var textDesc = cancellation.IsAmountPercentage ? $"{cancellation.PenaltyAmount}% of Total Amount" : $"{cancellation.PenaltyAmount}";
                        return $"{textDesc} penalty after before {hourValue} of checkin date.";
                    default:
                        return "";
                }
            }
            else
                return $"Free Cancellation before {hourValue} of checkin date.";

        }
    }
}
