using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Contracts.Persistence.Forex;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Client.Queries.RoomConfirmation
{
    public class RoomConfirmationQueryHandler : IRequestHandler<RoomConfirmationQuery, ResponseModel<RoomConfirmationDto>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IRequestCurrencyService _currency;

        public RoomConfirmationQueryHandler(IRepositoryManager repository, IRequestCurrencyService currency)
        {
            _repository = repository;
            _currency = currency;
        }

        public async Task<ResponseModel<RoomConfirmationDto>> Handle(RoomConfirmationQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelBookingService.GetData(request);
            foreach(var room in data.roomList)
            {
                room.DisplayPrice = (double)(await _currency.ConvertToCurrent("MYR", (decimal)room.PriceSelected));
                room.Currency = _currency.Current.Currency;
            }
            return new ResponseModel<RoomConfirmationDto>
            {
                Data = data,
                Succeeded = true,
                Message = "Rooms available."
            };
        }
    }
}
