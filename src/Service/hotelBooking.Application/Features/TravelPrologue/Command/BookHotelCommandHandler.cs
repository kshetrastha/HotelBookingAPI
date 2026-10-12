using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.TravelPrologue;
using hotelBooking.Domain.Entities.TravelPrologue;
using hotelBooking.Shared.TravelPrologueModel;
using MediatR;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Metadata;

namespace hotelBooking.Application.Features.TravelPrologue.Command
{
    public class BookHotelCommandHandler : IRequestHandler<BookHotelCommand, ResponseModel<BookingOrder>>
    {
        private ITravelPrologueService _travelPrologueService;

        public BookHotelCommandHandler(ITravelPrologueService travelPrologueService)
        {
            _travelPrologueService = travelPrologueService;
        }

        public async Task<ResponseModel<BookingOrder>> Handle(BookHotelCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _travelPrologueService.BookOrder(request);             

                return data;
            }
            catch (Exception ex)
            {
                return new();
            }

        }
       
    }
}
