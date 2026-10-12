using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelTransaction.Dto
{
    public class HotelTransactionPaginationModel : PaginationModel
    {
        public HotelTransactionPaginationModel(PaginationSetting setting)
        {
            PaginationSetting = setting;
            TransactionList = new List<HotelTransactionDetailDto>();
        }
        public List<HotelTransactionDetailDto> TransactionList { get; set; }
    }
}
