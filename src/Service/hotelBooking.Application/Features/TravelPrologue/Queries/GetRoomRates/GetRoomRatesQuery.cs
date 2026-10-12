using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.TravelPrologue;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Models.TravelPrologue;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using MediatR;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace hotelBooking.Application.Features.TravelPrologue.Queries.GetRoomRates
{
    public class GetRoomRatesQuery : TPHotelCheckoutModel, IRequest<ResponseModel<TPHotelCheckoutModel>>
    {
    }

    public class GetRoomRatesQueryHandler : IRequestHandler<GetRoomRatesQuery, ResponseModel<TPHotelCheckoutModel>>
    {
        private readonly ITravelPrologueService _travelPrologueService;
        private readonly IRepositoryManager _repository;
        public GetRoomRatesQueryHandler(ITravelPrologueService travelPrologueService, IRepositoryManager repository)
        {
            _travelPrologueService = travelPrologueService;
            _repository = repository;
        }
        public async Task<ResponseModel<TPHotelCheckoutModel>> Handle(GetRoomRatesQuery request, CancellationToken cancellationToken)
        {
            var result = await _travelPrologueService.GetRoomRates(request);
            var surcharges = await _repository.externalHotelSurchaseRepository.GetAllActive();

            result.ExternalSurcharges = surcharges;

            return new ResponseModel<TPHotelCheckoutModel>
            {
                Succeeded = true,
                Data = result
            };
        }
    }

}
