using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Contracts.Persistence.Forex;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Client.Queries.BookingDetail
{
    public class BookingDetailQueryHandler : IRequestHandler<BookingDetailQuery, ResponseModel<ExendedBookingDetailDto>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IRequestCurrencyService _currency;
        public BookingDetailQueryHandler(IRepositoryManager repository, IRequestCurrencyService currency)
        {
            _repository = repository;
            _currency = currency;
        }

        public async Task<ResponseModel<ExendedBookingDetailDto>> Handle(BookingDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.bookingDetailRepository.GetDetail(request.BookingId);
            data.DisplayAmount = await _currency.ConvertToCurrent("MYR", data?.TotalAmount??0);
            data.Currency =  _currency.Current.Currency;
            return new ResponseModel<ExendedBookingDetailDto>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
