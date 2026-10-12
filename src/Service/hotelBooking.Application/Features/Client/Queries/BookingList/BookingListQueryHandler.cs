using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.AppClients;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Contracts.Persistence.Forex;
using hotelBooking.Application.Features.Client.Queries.BookingList.Models;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Client.Queries.BookingList
{
    public class BookingListQueryHandler : IRequestHandler<BookingListQuery, ResponseModel<BookingPaginationDto>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IRequestCurrencyService _currency;
        private readonly IAppClientContext _appClientContext;

        public BookingListQueryHandler(IRepositoryManager repository, IRequestCurrencyService currency, IAppClientContext appClientContext)
        {
            _repository = repository;
            _currency = currency;
            _appClientContext = appClientContext;
        }


        public async Task<ResponseModel<BookingPaginationDto>> Handle(BookingListQuery request, CancellationToken cancellationToken)
        {
            if(request.GetCurrentAppData)
            {
                request.CurrentAppId = _appClientContext.Client;
            }
            else if(request.SelectedApp !=null && request.SelectedApp.HasValue && request.SelectedApp.Value != Guid.Empty)
            {
                request.CurrentAppId = request.SelectedApp;

            }
            var data = await _repository.bookingDetailRepository.GetList(request);
            foreach (var item in data.DataList)
            {
                string savedCurrency = "MYR";
                if (item.IsTravelAffiliates)
                {
                    savedCurrency = "SGD";
                }
                item.DisplayTotalAmount = await _currency.ConvertToCurrent(savedCurrency, item.TotalAmount);
                item.DisplayPaidAmount = await _currency.ConvertToCurrent(savedCurrency, item.PaidAmount);
                item.DisplayDiscountAmount = await _currency.ConvertToCurrent(savedCurrency, item.DiscountAmount);
                item.Currency = _currency.Current.Currency;
            }
            return new ResponseModel<BookingPaginationDto>
            {
                Succeeded = true,
                Message = MessageConstants.Fetched,
                Data = data
            };
        }
    }
}
