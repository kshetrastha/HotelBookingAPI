using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelTransaction.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelTransaction
{
    public class GetHotelTransactionQuery : PaginationModel,IRequest<ResponseModel<HotelTransactionPaginationModel>>
    {
        public Guid? HotelId { get; set; }
        public DateOnly? startDate  { get; set; }
        public DateOnly? endDate  { get; set; }
        public Guid? SelectedApp { get; set; }

    }
}
