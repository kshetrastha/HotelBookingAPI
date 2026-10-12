using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Booking.DataTransferObjects;

namespace hotelBooking.Application.Features.Client.Queries.LoyaltyTransaction.Models
{
    public class LoyaltyTransactionPaginationDto : PaginationModel
    {
        public LoyaltyTransactionPaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            DataList = new List<LoyaltyPointDto>();
        }
        public List<LoyaltyPointDto> DataList { get; set; }
    }
}
