using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.DeleteHotelRestriction
{
    public class DeleteHotelRestrictionCommand : IRequest<ResponseModel<string>>
    {
        public required Guid Id { get; set; }
    }
}
