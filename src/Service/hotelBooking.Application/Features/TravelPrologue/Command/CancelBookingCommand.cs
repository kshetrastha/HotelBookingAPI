using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.TravelPrologue;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.TravelPrologue.Command
{
    public class CancelBookingCommand : IRequest<ResponseModel<string>>
    {
        public Guid BookingOrderId { get; set; }
    }
    public class CancelBookingCommandHandler : IRequestHandler<CancelBookingCommand, ResponseModel<string>>
    {
        ITravelPrologueService _travelPrologueService;

        public CancelBookingCommandHandler(ITravelPrologueService travelPrologueService)
        {
            _travelPrologueService = travelPrologueService;
        }

        public async Task<ResponseModel<string>> Handle(CancelBookingCommand request, CancellationToken cancellationToken)
        {
            return await _travelPrologueService.CancelOrder(request.BookingOrderId);
        }
    }
}
