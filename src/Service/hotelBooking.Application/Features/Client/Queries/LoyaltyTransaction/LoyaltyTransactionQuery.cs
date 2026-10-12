using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Client.Queries.LoyaltyTransaction.Models;
using MediatR;

namespace hotelBooking.Application.Features.Client.Queries.LoyaltyTransaction
{
    public class LoyaltyTransactionQuery : PaginationModel, IRequest<ResponseModel<LoyaltyTransactionPaginationDto>>
    {
        public Guid? UserId { get; set; }
        public Guid? HotelDetailsId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
